using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AppraisalPortal.Api;

/// <summary>
/// HTTP caching filter: sets Cache-Control and a deterministic ETag, and answers a
/// matching If-None-Match with 304 Not Modified. Runs as an ASP.NET Core result filter,
/// so it works with any IActionResult the action returns.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
public class HttpCacheAttribute : Attribute, IAsyncResultFilter
{
    public int DurationSeconds { get; set; } = 60;

    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        var request = context.HttpContext.Request;
        var resource = (request.Path.Value ?? string.Empty) + request.QueryString.Value;
        var etag = BuildETag(resource);
        var bareEtag = etag.Trim('"');

        if (request.Headers.IfNoneMatch.Any(value =>
                string.Equals(value, etag, StringComparison.Ordinal) ||
                string.Equals(value?.Trim('"'), bareEtag, StringComparison.Ordinal)))
        {
            context.Result = new StatusCodeResult(StatusCodes.Status304NotModified);
        }

        context.HttpContext.Response.Headers.ETag = etag;
        context.HttpContext.Response.Headers.CacheControl = $"public, max-age={DurationSeconds}";

        await next();
    }

    private static string BuildETag(string resource)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(resource));
        return $"\"{Convert.ToHexString(hash).ToLowerInvariant()}\"";
    }
}
