using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AppraisalPortal.Api;

/// <summary>
/// Cross-cutting action logging through the built-in ILogger. Registered with
/// AddService&lt;LoggingFilter&gt;() so DI supplies the logger, not an attribute.
/// </summary>
public class LoggingFilter(ILogger<LoggingFilter> logger) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var stopwatch = Stopwatch.StartNew();
        var executed = await next();
        stopwatch.Stop();

        var statusCode = executed.Result switch
        {
            ObjectResult objectResult => objectResult.StatusCode ?? StatusCodes.Status200OK,
            StatusCodeResult statusCodeResult => statusCodeResult.StatusCode,
            _ => executed.HttpContext.Response.StatusCode
        };

        logger.LogInformation(
            "Action {Action} -> {StatusCode} in {ElapsedMs:0.00}ms",
            context.ActionDescriptor.DisplayName,
            statusCode,
            stopwatch.Elapsed.TotalMilliseconds);
    }
}
