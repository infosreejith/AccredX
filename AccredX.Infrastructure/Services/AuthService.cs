using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AccredX.Domain;
using AccredX.Domain.Data;
using AccredX.Domain.Services;

namespace AccredX.Infrastructure.Services;

/// <summary>
/// Handles authentication via the AccredX REST API.
/// Token persistence is intentionally left to the caller (MAUI layer)
/// so this library stays free of platform-specific APIs.
/// </summary>
public sealed class AuthService : IAuthService
{
    const string LoginEndpoint = "auth/login";

    readonly HttpClient _httpClient;
    readonly JsonSerializerOptions _jsonOptions;

    public AuthService(IPlatformService platformService)
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(platformService.GetPlatformValue(
                "http://10.0.2.2:5072/api/",
                "http://localhost:5072/api/")),
            Timeout = TimeSpan.FromSeconds(30)
        };

        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            TypeInfoResolver = WebApiTypesContext.Default
        };
    }

    /// <inheritdoc/>
    public async Task<LoginResult> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync(
                LoginEndpoint, request, _jsonOptions, ct).ConfigureAwait(false);

            if (response.IsSuccessStatusCode)
                return await ParseSuccessAsync(response, ct);

            // For error responses, try to read the API error envelope first so we
            // can show the server's own message (e.g. "Invalid username or password.").
            var errorMessage = await TryReadErrorMessageAsync(response, ct);

            return response.StatusCode switch
            {
                HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden
                    => Fail(errorMessage ?? "Invalid username or password. Please try again."),

                HttpStatusCode.TooManyRequests
                    => Fail(errorMessage ?? "Too many login attempts. Please wait a moment and try again."),

                HttpStatusCode.ServiceUnavailable or HttpStatusCode.GatewayTimeout
                    => Fail(errorMessage ?? "The server is temporarily unavailable. Please try again later."),

                _ => Fail(errorMessage ?? $"Login failed (HTTP {(int)response.StatusCode}). Please contact support.")
            };
        }
        catch (HttpRequestException ex)
        {
            Debug.WriteLine($"[AuthService] Network error: {ex.Message}");
            return Fail("Cannot reach the server. Please check your internet connection.");
        }
        catch (TaskCanceledException ex) when (!ct.IsCancellationRequested)
        {
            Debug.WriteLine($"[AuthService] Request timed out: {ex.Message}");
            return Fail("The request timed out. Please try again.");
        }
        catch (TaskCanceledException)
        {
            return Fail("Login was cancelled.");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[AuthService] Unexpected error: {ex}");
            return Fail("An unexpected error occurred. Please try again.");
        }
    }

    /// <inheritdoc/>
    public Task LogoutAsync()
    {
        // Token removal is handled by the MAUI layer (SecureStorage).
        // Nothing to clean up here, but the method exists so callers can
        // also add server-side revocation later without changing the interface.
        return Task.CompletedTask;
    }

    // ── helpers ──────────────────────────────────────────────────────────────

    async Task<LoginResult> ParseSuccessAsync(HttpResponseMessage response, CancellationToken ct)
    {
        try
        {
            // The API wraps every response in { "success": true, "data": { … }, "error": null }.
            // Deserialize the envelope first, then extract the inner LoginResponse.
            var envelope = await response.Content
                .ReadFromJsonAsync<ApiEnvelope<LoginResponse>>(_jsonOptions, ct)
                .ConfigureAwait(false);

            if (envelope is null || !envelope.Success || envelope.Data is null)
            {
                var apiError = envelope?.Error?.Message;
                return Fail(string.IsNullOrWhiteSpace(apiError)
                    ? "The server returned an unexpected response. Please try again."
                    : apiError);
            }

            var data = envelope.Data;
            if (string.IsNullOrWhiteSpace(data.Token))
                return Fail("The server returned an empty token. Please try again.");

            return new LoginResult(
                Success: true,
                Role:    string.IsNullOrWhiteSpace(data.Role) ? "User" : data.Role,
                Token:   data.Token);
        }
        catch (JsonException ex)
        {
            Debug.WriteLine($"[AuthService] JSON parse error: {ex.Message}");
            return Fail("Unexpected response format from server.");
        }
    }

    async Task<string?> TryReadErrorMessageAsync(HttpResponseMessage response, CancellationToken ct)
    {
        try
        {
            var envelope = await response.Content
                .ReadFromJsonAsync<ApiEnvelope<LoginResponse>>(_jsonOptions, ct)
                .ConfigureAwait(false);
            return envelope?.Error?.Message;
        }
        catch
        {
            return null; // body was not JSON or couldn't be parsed — fall back to generic message
        }
    }

    static LoginResult Fail(string message) => new(Success: false, ErrorMessage: message);
}
