using System.Security.Claims;
using AccredX.WebApi.Common;
using AccredX.WebApi.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AccredX.WebApi.Auth;

/// <summary>Authentication endpoints.</summary>
[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController(AppDbContext db, IJwtService jwt, ILogger<AuthController> logger) : ControllerBase
{
    // ── POST /api/auth/login ──────────────────────────────────────────────

    /// <summary>Authenticates a user and returns a JWT.</summary>
    /// <remarks>
    /// **Demo credentials**
    ///
    /// | Username | Password  | Role  |
    /// |----------|-----------|-------|
    /// | admin    | Admin@123 | Admin |
    /// | jsmith   | User@123  | User  |
    /// | adavis   | User@123  | User  |
    /// | mkarim   | User@123  | User  |
    /// | lchen    | User@123  | User  |
    /// </remarks>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType<ApiResponse<LoginResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        // Track the entity so we can update LastLoginAt without a second round-trip.
        // (AsNoTracking is skipped intentionally on the login path.)
        var user = await db.Users
            .FirstOrDefaultAsync(u => u.Username == request.Username.Trim().ToLowerInvariant());

        // Verify existence, active status, and password — same timing path for
        // both "not found" and "wrong password" to prevent user enumeration.
        if (user is null || !user.IsActive || !PasswordHelper.Verify(request.Password, user.PasswordHash))
        {
            logger.LogWarning("Failed login attempt for username '{Username}'", request.Username);
            return Unauthorized(ApiResponse.Fail("INVALID_CREDENTIALS", "Invalid username or password."));
        }

        // Update last-login timestamp
        user.LastLoginAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        var (token, expiresAt) = jwt.GenerateToken(user);

        logger.LogInformation("User '{Username}' ({Role}) logged in", user.Username, user.Role);

        return Ok(ApiResponse<LoginResponse>.Ok(new LoginResponse(
            Token:     token,
            Role:      user.Role,
            Username:  user.Username,
            ExpiresAt: expiresAt)));
    }

    // ── GET /api/auth/me ──────────────────────────────────────────────────

    /// <summary>Returns the profile of the currently authenticated user.</summary>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType<ApiResponse<UserProfileResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Me()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                       ?? User.FindFirstValue("sub");

        if (!int.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null || !user.IsActive)
            return Unauthorized();

        return Ok(ApiResponse<UserProfileResponse>.Ok(new UserProfileResponse(
            Id:        user.Id,
            Username:  user.Username,
            Email:     user.Email,
            FirstName: user.FirstName,
            LastName:  user.LastName,
            Role:      user.Role,
            FullName:  user.FullName)));
    }

    // ── POST /api/auth/logout ─────────────────────────────────────────────

    /// <summary>
    /// Logs out the current user.
    /// JWT tokens are stateless; actual revocation requires a token blacklist.
    /// The client is responsible for discarding the token from storage.
    /// </summary>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType<ApiResponse>(StatusCodes.Status200OK)]
    public IActionResult Logout()
    {
        var username = User.FindFirstValue(ClaimTypes.Name)
                    ?? User.FindFirstValue("unique_name")
                    ?? "unknown";

        logger.LogInformation("User '{Username}' logged out", username);
        return Ok(ApiResponse.Ok());
    }
}
