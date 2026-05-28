namespace AccredX.Domain.Data;

/// <summary>
/// Mirrors the <c>ApiResponse&lt;T&gt;</c> envelope that every AccredX API endpoint returns:
/// <code>{ "success": true, "data": { … }, "error": null }</code>
/// Used by Infrastructure services to unwrap typed responses.
/// </summary>
public class ApiEnvelope<T>
{
    public bool       Success { get; set; }
    public T?         Data    { get; set; }
    public ApiEnvelopeError? Error { get; set; }
}

public class ApiEnvelopeError
{
    public string Code    { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
