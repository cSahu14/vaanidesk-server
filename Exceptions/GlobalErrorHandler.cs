using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
namespace vani_desk.Exceptions;

public class GlobalErrorHandler : IExceptionHandler
{
    private readonly ILogger<GlobalErrorHandler> _logger;

    public GlobalErrorHandler(ILogger<GlobalErrorHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        _logger.LogError(exception, "Internal server error");

        var details = new ProblemDetails { Status = 500, Title = "Internal server error.", Detail = "An unexpected error occurred. Please try again later." };

        details.Extensions["traceId"] = httpContext.TraceIdentifier;

        httpContext.Response.StatusCode = 500;

        await httpContext.Response.WriteAsJsonAsync(details, cancellationToken);

        return true;
    }
}