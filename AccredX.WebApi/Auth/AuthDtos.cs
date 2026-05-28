using System.ComponentModel.DataAnnotations;

namespace AccredX.WebApi.Auth;

// ── Requests ─────────────────────────────────────────────────────────────────

/// <summary>POST /api/auth/login body.</summary>
public record LoginRequest(
    [Required, StringLength(64)]  string Username,
    [Required, StringLength(128)] string Password
);

// ── Responses ────────────────────────────────────────────────────────────────

/// <summary>
/// Returned on successful login.
/// Property names match <c>AccredX.Domain.Data.LoginResponse</c> so the MAUI
/// JSON deserializer works without any mapping.
/// </summary>
public record LoginResponse(
    string   Token,
    string   Role,
    string   Username,
    DateTime ExpiresAt
);

/// <summary>Returned by GET /api/auth/me.</summary>
public record UserProfileResponse(
    int    Id,
    string Username,
    string Email,
    string FirstName,
    string LastName,
    string Role,
    string FullName
);
