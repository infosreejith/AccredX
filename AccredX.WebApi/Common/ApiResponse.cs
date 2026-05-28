namespace AccredX.WebApi.Common;

/// <summary>
/// Standard JSON envelope for all API responses.
/// Success: { "success": true,  "data": { … } }
/// Error:   { "success": false, "error": { "code": "…", "message": "…" } }
/// </summary>
public class ApiResponse<T>
{
    public bool    Success { get; init; }
    public T?      Data    { get; init; }
    public ApiError? Error { get; init; }

    public static ApiResponse<T> Ok(T data)
        => new() { Success = true, Data = data };

    public static ApiResponse<T> Fail(string code, string message)
        => new() { Success = false, Error = new ApiError(code, message) };
}

/// <summary>Non-generic convenience — for endpoints that return no data on success.</summary>
public class ApiResponse : ApiResponse<object?>
{
    public static ApiResponse Ok()
        => new() { Success = true };

    public new static ApiResponse Fail(string code, string message)
        => new() { Success = false, Error = new ApiError(code, message) };
}

public record ApiError(string Code, string Message);
