using AccredX.Domain.Data;

namespace AccredX.Domain.Services;

public interface IAuthService
{
    /// <summary>
    /// Authenticates the user against the API.
    /// Returns a <see cref="LoginResult"/> — never throws for expected failures.
    /// </summary>
    Task<LoginResult> LoginAsync(LoginRequest request, CancellationToken ct = default);

    /// <summary>Clears any cached credentials from secure storage.</summary>
    Task LogoutAsync();
}
