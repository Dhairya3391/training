// Module: CorrelationIdMiddleware
// Purpose: tracks requests in response headers and logs.
// Description: part of the appraisal portal API.
// Original Author: dhairya

using System.Diagnostics;

namespace BasicApi.Middleware;

/// <summary>Custom middleware: correlation ID + one structured log line per request.</summary>
public sealed class CorrelationIdMiddleware(RequestDelegate next, ILogger<CorrelationIdMiddleware> logger)
{
    public const string HeaderName = "X-Correlation-ID";
    private const int MaxCorrelationIdLength = 128;

    public async Task InvokeAsync(HttpContext context)
    {
        var suppliedId = context.Request.Headers[HeaderName].FirstOrDefault();
        var correlationId = !string.IsNullOrWhiteSpace(suppliedId)
            && suppliedId.Length <= MaxCorrelationIdLength
            && !suppliedId.Any(char.IsControl)
                ? suppliedId
                : context.TraceIdentifier;
        context.TraceIdentifier = correlationId;
        context.Response.Headers[HeaderName] = correlationId;

        using (logger.BeginScope("CorrelationId: {CorrelationId}", correlationId))
        {
            var started = Stopwatch.GetTimestamp();
            await next(context);
            logger.LogInformation(
                "{Method} {Path} responded {StatusCode} in {ElapsedMs:0.0} ms",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                Stopwatch.GetElapsedTime(started).TotalMilliseconds);
        }
    }
}
