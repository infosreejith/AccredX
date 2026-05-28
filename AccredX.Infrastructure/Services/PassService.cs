using System.Diagnostics;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using AccredX.Domain;
using AccredX.Domain.Data;
using AccredX.Domain.Services;

namespace AccredX.Infrastructure.Services;

/// <summary>
/// Calls the AccredX REST API to create and submit accreditation pass applications.
/// Auth token is passed per-call so the singleton HttpClient stays thread-safe.
/// </summary>
public sealed class PassService : IPassService
{
    readonly HttpClient _httpClient;
    readonly JsonSerializerOptions _jsonOptions;

    public PassService(IPlatformService platformService)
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
    public Task<PassResult> CreateDraftAsync(
        string authToken, CreatePassRequest request, CancellationToken ct = default)
        => SendApplicationAsync("applications/draft", authToken, request, ct);

    /// <inheritdoc/>
    public Task<PassResult> SubmitAsync(
        string authToken, CreatePassRequest request, CancellationToken ct = default)
        => SendApplicationAsync("applications/submit", authToken, request, ct);

    /// <summary>
    /// Shared implementation for both draft and submit — they have the same
    /// request shape, just different endpoints.
    /// </summary>
    async Task<PassResult> SendApplicationAsync(
        string endpoint, string authToken, CreatePassRequest request, CancellationToken ct)
    {
        try
        {
            var response = await PostAsync(endpoint, authToken, request, ct).ConfigureAwait(false);

            if (response.IsSuccessStatusCode)
            {
                var env = await response.Content
                    .ReadFromJsonAsync<ApiEnvelope<PassCreatedDto>>(_jsonOptions, ct)
                    .ConfigureAwait(false);

                if (env?.Success == true && env.Data is not null)
                    return new PassResult(true, env.Data.Id, env.Data.Status);

                return Fail(env?.Error?.Message ?? "Unexpected response from server.");
            }

            return Fail(await ReadErrorAsync(response, ct));
        }
        catch (HttpRequestException ex)
        {
            Debug.WriteLine($"[PassService] Network error: {ex.Message}");
            return Fail("Cannot reach the server. Please check your connection.");
        }
        catch (TaskCanceledException ex) when (!ct.IsCancellationRequested)
        {
            Debug.WriteLine($"[PassService] Timeout: {ex.Message}");
            return Fail("Request timed out. Please try again.");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[PassService] Error: {ex}");
            return Fail("An unexpected error occurred.");
        }
    }

    // ── helpers ───────────────────────────────────────────────────────────

    async Task<HttpResponseMessage> PostAsync(
        string endpoint, string authToken, CreatePassRequest body, CancellationToken ct)
    {
        using var content = JsonContent.Create(body, options: _jsonOptions);
        using var req = new HttpRequestMessage(HttpMethod.Post, endpoint) { Content = content };
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", authToken);
        return await _httpClient.SendAsync(req, ct).ConfigureAwait(false);
    }

    async Task<string> ReadErrorAsync(HttpResponseMessage response, CancellationToken ct)
    {
        try
        {
            var env = await response.Content
                .ReadFromJsonAsync<ApiEnvelope<PassCreatedDto>>(_jsonOptions, ct)
                .ConfigureAwait(false);
            return env?.Error?.Message ?? $"Error {(int)response.StatusCode}.";
        }
        catch
        {
            return $"Error {(int)response.StatusCode}.";
        }
    }

    static PassResult Fail(string message) => new(Success: false, ErrorMessage: message);
}
