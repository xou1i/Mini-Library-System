using System.Security.Claims;

namespace MiniLibrary.API.Middleware;

/// <summary>
/// Logs request path + time to console, adds a custom response header, and logs authenticated user id if present.
/// </summary>
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    public const string CustomHeaderName = "X-MiniLibrary-Request-Time";

    public RequestLoggingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path;
        var time = DateTime.UtcNow;
        Console.WriteLine($"[{time:O}] Request path: {path}");

        context.Response.OnStarting(() =>
        {
            context.Response.Headers.Append(CustomHeaderName, time.ToString("O"));
            return Task.CompletedTask;
        });

        await _next(context);

        var userIdClaim = context.User?.FindFirst("UserId")?.Value;
        if (!string.IsNullOrEmpty(userIdClaim))
            Console.WriteLine($"[{DateTime.UtcNow:O}] Authenticated UserId: {userIdClaim}");
    }
}
