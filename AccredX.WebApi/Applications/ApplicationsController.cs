using System.Security.Claims;
using AccredX.WebApi.Common;
using AccredX.WebApi.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AccredX.WebApi.Applications;

/// <summary>Accreditation pass applications.</summary>
[ApiController]
[Route("api/applications")]
[Authorize]
[Produces("application/json")]
public class ApplicationsController(AppDbContext db, ILogger<ApplicationsController> logger) : ControllerBase
{
    // ── GET /api/applications ─────────────────────────────────────────────

    /// <summary>
    /// Lists applications.
    /// Admin sees all; a standard User sees only their own.
    /// </summary>
    [HttpGet]
    [ProducesResponseType<ApiResponse<IEnumerable<ApplicationSummaryDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? status = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        pageSize = Math.Clamp(pageSize, 1, 100);
        page     = Math.Max(1, page);

        var query = db.Applications
            .AsNoTracking()
            .Include(a => a.User)
            .AsQueryable();

        // Standard users can only see their own applications
        if (!User.IsInRole(UserRoles.Admin))
        {
            var userId = GetCurrentUserId();
            if (userId is null) return Unauthorized();
            query = query.Where(a => a.UserId == userId.Value);
        }

        // Optional status filter
        if (!string.IsNullOrWhiteSpace(status) &&
            Enum.TryParse<ApplicationStatus>(status, ignoreCase: true, out var parsedStatus))
        {
            query = query.Where(a => a.Status == parsedStatus);
        }

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderByDescending(a => a.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new ApplicationSummaryDto(
                a.Id,
                $"{a.FirstName} {a.LastName}",
                a.Organisation,
                a.Category,
                a.Profession,
                a.Nationality,
                a.Status.ToString(),
                a.AccessZones,
                a.CreatedAt,
                a.SubmittedAt,
                a.User.Username))
            .ToListAsync();

        Response.Headers["X-Total-Count"] = totalCount.ToString();
        Response.Headers["X-Page"]        = page.ToString();
        Response.Headers["X-Page-Size"]   = pageSize.ToString();

        return Ok(ApiResponse<IEnumerable<ApplicationSummaryDto>>.Ok(items));
    }

    // ── GET /api/applications/{id} ────────────────────────────────────────

    /// <summary>Returns full details of a single application.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<ApiResponse<ApplicationDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetById(int id)
    {
        var app = await db.Applications
            .AsNoTracking()
            .Include(a => a.User)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (app is null)
            return NotFound(ApiResponse.Fail("NOT_FOUND", $"Application {id} not found."));

        // Standard users can only see their own
        if (!User.IsInRole(UserRoles.Admin) && app.UserId != GetCurrentUserId())
            return Forbid();

        return Ok(ApiResponse<ApplicationDetailDto>.Ok(MapToDetail(app)));
    }

    // ── POST /api/applications ────────────────────────────────────────────

    /// <summary>
    /// Creates a new application draft.
    /// Alias: <see cref="SaveDraft"/> — prefer the named endpoint for new integrations.
    /// </summary>
    [HttpPost]
    [ProducesResponseType<ApiResponse<ApplicationDetailDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status401Unauthorized)]
    public Task<IActionResult> Create([FromBody] CreateApplicationRequest request)
        => SaveDraft(request);

    // ── POST /api/applications/draft ─────────────────────────────────────

    /// <summary>
    /// Saves an accreditation pass application as a <b>Draft</b>.
    /// The application can be edited and submitted later.
    /// </summary>
    /// <remarks>
    /// Returns HTTP 201 Created with the new application's full detail.
    /// The <c>id</c> in the response can be used for subsequent submit/approve/reject calls.
    /// </remarks>
    [HttpPost("draft")]
    [ProducesResponseType<ApiResponse<ApplicationDetailDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> SaveDraft([FromBody] CreateApplicationRequest request)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var app = BuildApplication(request, userId.Value, ApplicationStatus.Draft);

        db.Applications.Add(app);
        await db.SaveChangesAsync();
        await db.Entry(app).Reference(a => a.User).LoadAsync();

        logger.LogInformation("Draft application {Id} created by user {UserId}", app.Id, userId);

        return CreatedAtAction(nameof(GetById), new { id = app.Id },
            ApiResponse<ApplicationDetailDto>.Ok(MapToDetail(app)));
    }

    // ── POST /api/applications/submit ─────────────────────────────────────

    /// <summary>
    /// Creates an accreditation pass application and immediately <b>submits</b> it for
    /// admin review — a single atomic call (no separate draft step required).
    /// </summary>
    /// <remarks>
    /// Use this endpoint when the user taps <i>"Submit for Approval"</i> directly,
    /// rather than saving a draft first.
    /// Returns HTTP 201 Created with status <c>Submitted</c>.
    /// </remarks>
    [HttpPost("submit")]
    [ProducesResponseType<ApiResponse<ApplicationDetailDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateAndSubmit([FromBody] CreateApplicationRequest request)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var app = BuildApplication(request, userId.Value, ApplicationStatus.Submitted);
        app.SubmittedAt = DateTime.UtcNow;

        db.Applications.Add(app);
        await db.SaveChangesAsync();
        await db.Entry(app).Reference(a => a.User).LoadAsync();

        logger.LogInformation(
            "Application {Id} created and submitted by user {UserId}", app.Id, userId);

        return CreatedAtAction(nameof(GetById), new { id = app.Id },
            ApiResponse<ApplicationDetailDto>.Ok(MapToDetail(app)));
    }

    // ── PUT /api/applications/{id}/submit ─────────────────────────────────

    /// <summary>Submits a draft application for admin review.</summary>
    [HttpPut("{id:int}/submit")]
    [ProducesResponseType<ApiResponse<ApplicationDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Submit(int id)
    {
        var app = await db.Applications.Include(a => a.User).FirstOrDefaultAsync(a => a.Id == id);
        if (app is null)
            return NotFound(ApiResponse.Fail("NOT_FOUND", $"Application {id} not found."));

        if (!User.IsInRole(UserRoles.Admin) && app.UserId != GetCurrentUserId())
            return Forbid();

        if (app.Status != ApplicationStatus.Draft)
            return Conflict(ApiResponse.Fail("INVALID_STATE",
                $"Only Draft applications can be submitted. Current status: {app.Status}."));

        app.Status      = ApplicationStatus.Submitted;
        app.SubmittedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return Ok(ApiResponse<ApplicationDetailDto>.Ok(MapToDetail(app)));
    }

    // ── PUT /api/applications/{id}/approve ────────────────────────────────

    /// <summary>Approves a submitted application. Admin only.</summary>
    [HttpPut("{id:int}/approve")]
    [Authorize(Roles = UserRoles.Admin)]
    [ProducesResponseType<ApiResponse<ApplicationDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Approve(int id, [FromBody] ReviewRequest? review = null)
    {
        var app = await db.Applications.Include(a => a.User).FirstOrDefaultAsync(a => a.Id == id);
        if (app is null)
            return NotFound(ApiResponse.Fail("NOT_FOUND", $"Application {id} not found."));

        if (app.Status is not (ApplicationStatus.Submitted or ApplicationStatus.UnderReview))
            return Conflict(ApiResponse.Fail("INVALID_STATE",
                $"Cannot approve application with status '{app.Status}'."));

        app.Status     = ApplicationStatus.Approved;
        app.ReviewedAt = DateTime.UtcNow;
        app.ReviewedBy = User.FindFirstValue("unique_name") ?? User.Identity?.Name;
        if (!string.IsNullOrWhiteSpace(review?.Remarks))
            app.Remarks = review.Remarks;

        await db.SaveChangesAsync();
        return Ok(ApiResponse<ApplicationDetailDto>.Ok(MapToDetail(app)));
    }

    // ── PUT /api/applications/{id}/reject ─────────────────────────────────

    /// <summary>Rejects a submitted application. Admin only.</summary>
    [HttpPut("{id:int}/reject")]
    [Authorize(Roles = UserRoles.Admin)]
    [ProducesResponseType<ApiResponse<ApplicationDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Reject(int id, [FromBody] ReviewRequest? review = null)
    {
        var app = await db.Applications.Include(a => a.User).FirstOrDefaultAsync(a => a.Id == id);
        if (app is null)
            return NotFound(ApiResponse.Fail("NOT_FOUND", $"Application {id} not found."));

        if (app.Status is not (ApplicationStatus.Submitted or ApplicationStatus.UnderReview))
            return Conflict(ApiResponse.Fail("INVALID_STATE",
                $"Cannot reject application with status '{app.Status}'."));

        app.Status     = ApplicationStatus.Rejected;
        app.ReviewedAt = DateTime.UtcNow;
        app.ReviewedBy = User.FindFirstValue("unique_name") ?? User.Identity?.Name;
        if (!string.IsNullOrWhiteSpace(review?.Remarks))
            app.Remarks = review.Remarks;

        await db.SaveChangesAsync();
        return Ok(ApiResponse<ApplicationDetailDto>.Ok(MapToDetail(app)));
    }

    // ── helpers ───────────────────────────────────────────────────────────

    int? GetCurrentUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                 ?? User.FindFirstValue("sub");
        return int.TryParse(claim, out var id) ? id : null;
    }

    /// <summary>
    /// Maps a <see cref="CreateApplicationRequest"/> into a new <see cref="AccredApplication"/>
    /// with the given status. Shared by SaveDraft and CreateAndSubmit.
    /// </summary>
    static AccredApplication BuildApplication(
        CreateApplicationRequest r, int userId, ApplicationStatus status)
        => new()
        {
            UserId       = userId,
            FirstName    = r.FirstName,
            LastName     = r.LastName,
            PopularName  = r.PopularName,
            Organisation = r.Organisation,
            Category     = r.Category,
            Profession   = r.Profession,
            PhoneNo      = r.PhoneNo,
            Email        = r.Email,
            PassportNo   = r.PassportNo,
            DateOfBirth  = r.DateOfBirth,
            EmiratesId   = r.EmiratesId,
            Nationality  = r.Nationality,
            NameArabic   = r.NameArabic,
            UaepId       = r.UaepId,
            AccessZones  = r.AccessZones,
            Remarks      = r.Remarks,
            Status        = status,
            CreatedAt    = DateTime.UtcNow
        };

    static ApplicationDetailDto MapToDetail(AccredApplication a) => new(
        a.Id,
        a.FirstName, a.LastName, a.PopularName,
        a.Organisation, a.Category, a.Profession,
        a.PhoneNo, a.Email,
        a.PassportNo, a.DateOfBirth, a.EmiratesId,
        a.Nationality, a.NameArabic, a.UaepId,
        a.AccessZones,
        a.Status.ToString(), a.Remarks,
        a.CreatedAt, a.SubmittedAt, a.ReviewedAt, a.ReviewedBy,
        a.User.Username, a.User.FullName);
}

// ── DTOs ──────────────────────────────────────────────────────────────────────

public record ApplicationSummaryDto(
    int       Id,
    string    ApplicantName,
    string?   Organisation,
    string?   Category,
    string?   Profession,
    string?   Nationality,
    string    Status,
    string?   AccessZones,
    DateTime  CreatedAt,
    DateTime? SubmittedAt,
    string    SubmittedByUsername
);

public record ApplicationDetailDto(
    int       Id,
    string    FirstName,
    string    LastName,
    string?   PopularName,
    string?   Organisation,
    string?   Category,
    string?   Profession,
    string?   PhoneNo,
    string?   Email,
    string?   PassportNo,
    DateTime? DateOfBirth,
    string?   EmiratesId,
    string?   Nationality,
    string?   NameArabic,
    string?   UaepId,
    string?   AccessZones,
    string    Status,
    string?   Remarks,
    DateTime  CreatedAt,
    DateTime? SubmittedAt,
    DateTime? ReviewedAt,
    string?   ReviewedBy,
    string    OwnerUsername,
    string    OwnerFullName
);

public record CreateApplicationRequest(
    string    FirstName,
    string    LastName,
    string?   PopularName,
    string?   Organisation,
    string?   Category,
    string?   Profession,
    string?   PhoneNo,
    string?   Email,
    string?   PassportNo,
    DateTime? DateOfBirth,
    string?   EmiratesId,
    string?   Nationality,
    string?   NameArabic,
    string?   UaepId,
    string?   AccessZones,
    string?   Remarks
);

public record ReviewRequest(string? Remarks);
