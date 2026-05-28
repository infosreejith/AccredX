using System.Security.Claims;
using AccredX.WebApi.Common;
using AccredX.WebApi.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AccredX.WebApi.Dashboard;

/// <summary>Dashboard statistics.</summary>
[ApiController]
[Route("api/dashboard")]
[Authorize]
[Produces("application/json")]
public class DashboardController(AppDbContext db) : ControllerBase
{
    // ── GET /api/dashboard/stats ──────────────────────────────────────────

    /// <summary>
    /// Returns dashboard statistics.
    /// Admin gets global stats; a standard User gets their own stats.
    /// </summary>
    [HttpGet("stats")]
    [ProducesResponseType<ApiResponse<DashboardStatsDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStats()
    {
        if (User.IsInRole(UserRoles.Admin))
            return Ok(ApiResponse<DashboardStatsDto>.Ok(await GetAdminStatsAsync()));

        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();
        return Ok(ApiResponse<DashboardStatsDto>.Ok(await GetUserStatsAsync(userId.Value)));
    }

    // ── GET /api/dashboard/recent-applications ────────────────────────────

    /// <summary>
    /// Returns the 5 most-recently updated applications.
    /// Admin sees all; User sees only their own.
    /// </summary>
    [HttpGet("recent-applications")]
    [ProducesResponseType<ApiResponse<IEnumerable<RecentApplicationDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRecentApplications()
    {
        var query = db.Applications.AsNoTracking().AsQueryable();

        if (!User.IsInRole(UserRoles.Admin))
        {
            var userId = GetCurrentUserId();
            if (userId is null) return Unauthorized();
            query = query.Where(a => a.UserId == userId.Value);
        }

        var items = await query
            .OrderByDescending(a => a.SubmittedAt ?? a.CreatedAt)
            .Take(5)
            .Select(a => new RecentApplicationDto(
                a.Id,
                $"{a.FirstName} {a.LastName}",
                a.Organisation,
                a.Category,
                a.Status.ToString(),
                a.SubmittedAt ?? a.CreatedAt))
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<RecentApplicationDto>>.Ok(items));
    }

    // ── helpers ───────────────────────────────────────────────────────────

    async Task<DashboardStatsDto> GetAdminStatsAsync()
    {
        var allApps = await db.Applications.AsNoTracking()
            .GroupBy(_ => 1)
            .Select(g => new
            {
                Total       = g.Count(),
                Draft       = g.Count(a => a.Status == ApplicationStatus.Draft),
                Submitted   = g.Count(a => a.Status == ApplicationStatus.Submitted),
                UnderReview = g.Count(a => a.Status == ApplicationStatus.UnderReview),
                Approved    = g.Count(a => a.Status == ApplicationStatus.Approved),
                Rejected    = g.Count(a => a.Status == ApplicationStatus.Rejected),
                Revoked     = g.Count(a => a.Status == ApplicationStatus.Revoked)
            })
            .FirstOrDefaultAsync();

        var totalUsers    = await db.Users.CountAsync(u => u.IsActive);
        var pendingAction = (allApps?.Submitted ?? 0) + (allApps?.UnderReview ?? 0);

        return new DashboardStatsDto(
            TotalApplications: allApps?.Total       ?? 0,
            PendingAction:      pendingAction,
            Approved:           allApps?.Approved    ?? 0,
            Rejected:           allApps?.Rejected    ?? 0,
            Draft:              allApps?.Draft        ?? 0,
            TotalUsers:         totalUsers,
            Label:              "Global statistics");
    }

    async Task<DashboardStatsDto> GetUserStatsAsync(int userId)
    {
        var apps = await db.Applications.AsNoTracking()
            .Where(a => a.UserId == userId)
            .GroupBy(_ => 1)
            .Select(g => new
            {
                Total     = g.Count(),
                Draft     = g.Count(a => a.Status == ApplicationStatus.Draft),
                Submitted = g.Count(a => a.Status == ApplicationStatus.Submitted
                                       || a.Status == ApplicationStatus.UnderReview),
                Approved  = g.Count(a => a.Status == ApplicationStatus.Approved),
                Rejected  = g.Count(a => a.Status == ApplicationStatus.Rejected)
            })
            .FirstOrDefaultAsync();

        return new DashboardStatsDto(
            TotalApplications: apps?.Total     ?? 0,
            PendingAction:      apps?.Submitted ?? 0,
            Approved:           apps?.Approved  ?? 0,
            Rejected:           apps?.Rejected  ?? 0,
            Draft:              apps?.Draft     ?? 0,
            TotalUsers:         null,
            Label:              "My applications");
    }

    int? GetCurrentUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                 ?? User.FindFirstValue("sub");
        return int.TryParse(claim, out var id) ? id : null;
    }
}

// ── DTOs ──────────────────────────────────────────────────────────────────────

public record DashboardStatsDto(
    int    TotalApplications,
    int    PendingAction,
    int    Approved,
    int    Rejected,
    int    Draft,
    int?   TotalUsers,   // only populated for Admin
    string Label
);

public record RecentApplicationDto(
    int      Id,
    string   ApplicantName,
    string?  Organisation,
    string?  Category,
    string   Status,
    DateTime UpdatedAt
);
