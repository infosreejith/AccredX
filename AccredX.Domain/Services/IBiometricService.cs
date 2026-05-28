namespace AccredX.Domain.Services;

public interface IBiometricService
{
    /// <summary>Returns true if the device has biometric hardware AND enrolled credentials.</summary>
    Task<bool> IsAvailableAsync();

    /// <summary>
    /// Displays the platform biometric prompt (Face ID / fingerprint).
    /// Returns true if the user authenticates successfully.
    /// </summary>
    Task<bool> AuthenticateAsync(string reason, CancellationToken ct = default);
}
