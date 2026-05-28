using System.Net;
using System.Text.Json;

namespace AccredX.WebApi.Common;

/// <summary>
/// Catches any unhandled exception and returns a JSON error envelope
/// instead of ASP.NET's default HTML "Developer Exception Page".
/// </summary>
public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IHostEnvironment env) : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception for {Method} {Path}",
                context.Request.Method, context.Request.Path);

            context.Response.StatusCode  = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";

            var response = ApiResponse.Fail(
                "INTERNAL_ERROR",
                env.IsDevelopment()
                    ? ex.Message          // verbose in dev
                    : "An unexpected error occurred. Please try again later.");

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(response, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                }));
        }
    }
}
