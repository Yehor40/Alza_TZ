using System.Diagnostics;

namespace Alza_TZ.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var requestPath = context.Request.Path;
        var requestMethod = context.Request.Method;

        // Log request
        _logger.LogInformation("Incoming {Method} request to {Path}", requestMethod, requestPath);

        try
        {
            await _next(context);
            stopwatch.Stop();

            // Log successful response
            _logger.LogInformation(
                "Completed {Method} request to {Path} with status {StatusCode} in {ElapsedMilliseconds}ms",
                requestMethod, requestPath, context.Response.StatusCode, stopwatch.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex,
                "Failed {Method} request to {Path} with status {StatusCode} in {ElapsedMilliseconds}ms",
                requestMethod, requestPath, context.Response.StatusCode, stopwatch.ElapsedMilliseconds);
            throw;
        }
    }
}
