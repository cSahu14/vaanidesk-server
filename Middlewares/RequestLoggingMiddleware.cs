using System.Diagnostics;

namespace vani_desk.Middlewares;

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
        var sw = Stopwatch.StartNew();

        try
        {
            await _next(context);
        }
        finally
        {
            sw.Stop();

            _logger.LogInformation(
                "{Method} {Path} → {StatusCode} in {ElapsedMs} ms (trace {TraceId})",
                context.Request.Method, context.Request.Path, context.Response.StatusCode,
                sw.ElapsedMilliseconds, context.TraceIdentifier);
        }
    }
}