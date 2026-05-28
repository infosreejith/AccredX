using AccredX.WebApi.Common;
using AccredX.WebApi.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AccredX.WebApi.Users;

/// <summary>User management — Admin only.</summary>
[ApiController]
[Route("api/users")]
[Authorize(Roles = UserRoles.Admin)]
[Produces("application/json")]
public class UsersController(AppDbContext db) : ControllerBase
{
    // ── GET /api/users ────────────────────────────────────────────────────

    /// <summary>Returns all registered users.</summary>
    [HttpGet]
    [ProducesResponseType<ApiResponse<IEnumerable<UserListItemDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var users = await db.Users
            .AsNoTracking()
            .OrderBy(u => u.Role)
            .ThenBy(u => u.LastName)
            .Select(u => new UserListItemDto(
                u.Id, u.Username, u.Email,
                u.FirstName, u.LastName,
                u.Role, u.IsActive, u.CreatedAt, u.LastLoginAt))
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<UserListItemDto>>.Ok(users));
    }

    // ── GET /api/users/{id} ───────────────────────────────────────────────

    /// <summary>Returns a single user by ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<ApiResponse<UserDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
        if (user is null)
            return NotFound(ApiResponse.Fail("NOT_FOUND", $"User {id} not found."));

        var applicationCount = await db.Applications.CountAsync(a => a.UserId == id);

        return Ok(ApiResponse<UserDetailDto>.Ok(new UserDetailDto(
            user.Id, user.Username, user.Email,
            user.FirstName, user.LastName,
            user.Role, user.IsActive,
            user.CreatedAt, user.LastLoginAt,
            applicationCount)));
    }
}

// ── DTOs ──────────────────────────────────────────────────────────────────────

public record UserListItemDto(
    int       Id,
    string    Username,
    string    Email,
    string    FirstName,
    string    LastName,
    string    Role,
    bool      IsActive,
    DateTime  CreatedAt,
    DateTime? LastLoginAt
);

public record UserDetailDto(
    int       Id,
    string    Username,
    string    Email,
    string    FirstName,
    string    LastName,
    string    Role,
    bool      IsActive,
    DateTime  CreatedAt,
    DateTime? LastLoginAt,
    int       ApplicationCount
);
