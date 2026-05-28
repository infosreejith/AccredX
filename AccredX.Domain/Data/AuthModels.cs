namespace AccredX.Domain.Data;

/// <summary>Payload sent to POST /api/auth/login.</summary>
public record LoginRequest(string Username, string Password);

/// <summary>Successful response body from the auth endpoint.</summary>
public record LoginResponse(
    string Token,
    string Role,
    string Username,
    DateTime? ExpiresAt
);

/// <summary>
/// Domain result returned by <see cref="Services.IAuthService.LoginAsync"/>.
/// Keeps error-path information out of exceptions.
/// </summary>
public record LoginResult(
    bool Success,
    string? Role = null,
    string? Token = null,
    string? ErrorMessage = null
);
