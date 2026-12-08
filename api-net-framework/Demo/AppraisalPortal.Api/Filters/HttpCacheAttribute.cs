using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Web.Http.Filters;

namespace AppraisalPortal.Api
{
    /// <summary>
    /// HTTP caching filter: sets Cache-Control and a deterministic ETag and answers
    /// a matching If-None-Match with 304. In Web API 2 this is an ActionFilterAttribute
    /// rather than Core's IAsyncResultFilter.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
    public class HttpCacheAttribute : ActionFilterAttribute
    {
        public int DurationSeconds { get; set; }

        public HttpCacheAttribute()
        {
            DurationSeconds = 60;
        }

        public override void OnActionExecuted(HttpActionExecutedContext context)
        {
            var request = context.Request;
            var resource = request.RequestUri.AbsolutePath + request.RequestUri.Query;
            var etag = BuildETag(resource);
            var bareEtag = etag.Trim('"');

            var matches = request.Headers.IfNoneMatch.Any(tag =>
                tag.Tag == etag ||
                (tag.Tag != null && tag.Tag.Trim('"') == bareEtag));

            if (matches && context.Response != null)
            {
                context.Response.StatusCode = HttpStatusCode.NotModified;
                context.Response.Content = null;
            }

            if (context.Response != null)
            {
                context.Response.Headers.ETag = new EntityTagHeaderValue(etag);
                context.Response.Headers.CacheControl = new CacheControlHeaderValue
                {
                    Public = true,
                    MaxAge = TimeSpan.FromSeconds(DurationSeconds)
                };
            }
        }

        private static string BuildETag(string resource)
        {
            using (var sha = SHA256.Create())
            {
                var hash = sha.ComputeHash(Encoding.UTF8.GetBytes(resource));
                return "\"" + Hex.ToHex(hash) + "\"";
            }
        }

    }
}
