using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;

namespace AppraisalPortal.Api;

/// <summary>
/// Modern replacement for the old Web API exception filter. ASP.NET Core calls every
/// registered <see cref="IExceptionHandler"/> from UseExceptionHandler; this one turns
/// any unhandled exception into the demo's consistent ApiError body.
/// </summary>
public class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;
        logger.LogError(exception, "Unhandled exception. TraceId: {TraceId}", traceId);

        var statusCode = StatusCodes.Status500InternalServerError;
        var error = "server_error";
        var message = "An unexpected error occurred while processing the request.";

        if (exception is ApiException apiException)
        {
            statusCode = apiException.StatusCode;
            error = apiException.Error;
            message = apiException.Message;
        }

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(new ApiError
        {
            Error = error,
            Message = message,
            TraceId = traceId
        }, cancellationToken);

        return true;
    }
}
