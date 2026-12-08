using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace AppraisalPortal.Api
{
    /// <summary>
    /// Framework-side counterpart of Asp.Versioning's [ApiVersion]. Controllers
    /// declare the version they implement; Swagger grouping and the route prefixes
    /// use the same literal v1/v2 value.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class ApiVersionAttribute : Attribute
    {
        public string Version { get; private set; }

        public ApiVersionAttribute(string version)
        {
            Version = version;
        }
    }

    /// <summary>
    /// Enforces URL-segment versioning: /api/v1/... and /api/v2/... are valid,
    /// anything else (e.g. /api/v3/...) returns 404. Every response carries
    /// api-supported-versions, matching ReportApiVersions = true in the Core demo.
    /// </summary>
    public class ApiVersionMessageHandler : DelegatingHandler
    {
        private static readonly string[] Supported = { "1", "2" };
        private const string SupportedHeader = "api-supported-versions";

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var match = Regex.Match(request.RequestUri.AbsolutePath, @"^/api/v(\d+)/",
                RegexOptions.IgnoreCase);

            if (match.Success && !Supported.Contains(match.Groups[1].Value))
            {
                return request.CreateResponse(HttpStatusCode.NotFound);
            }

            if (match.Success)
            {
                request.Properties["api-version"] = match.Groups[1].Value;
            }

            var response = await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
            if (!response.Headers.Contains(SupportedHeader))
            {
                response.Headers.Add(SupportedHeader, new[] { "1.0", "2.0" });
            }
            return response;
        }
    }
}
