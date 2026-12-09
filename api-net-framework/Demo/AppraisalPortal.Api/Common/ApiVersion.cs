// Module: API versioning
// Purpose: discover which versions the controllers declare and resolve the version
//          from the URL, the query string or the X-Api-Version header.
// Original Author: dhairya

using System;
using System.Collections.Generic;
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
    /// Reads the versions declared by [ApiVersion] once. Adding a controller is enough
    /// for the handler and Swagger to pick the new version up.
    /// </summary>
    public static class ApiVersions
    {
        private static readonly Lazy<string[]> Declared = new Lazy<string[]>(Discover);

        public static IReadOnlyList<string> Supported
        {
            get { return Declared.Value; }
        }

        private static string[] Discover()
        {
            return typeof(ApiVersionAttribute).Assembly.GetTypes()
                .Where(type => type.IsClass && !type.IsAbstract)
                .SelectMany(type => type.GetCustomAttributes(typeof(ApiVersionAttribute), false)
                    .Cast<ApiVersionAttribute>())
                .Select(attribute => attribute.Version.Split('.')[0])
                .Distinct()
                .OrderBy(version => int.Parse(version))
                .ToArray();
        }
    }

    /// <summary>
    /// Enforces API versioning. The URL segment (/api/v1/...) is the canonical form;
    /// a query (?api-version=2.0) or the X-Api-Version header is rewritten to the same
    /// route, so all three schemes hit the same controllers. Unsupported versions
    /// (e.g. /api/v3/...) return 404, and every response advertises the supported ones.
    /// </summary>
    public class ApiVersionMessageHandler : DelegatingHandler
    {
        private static readonly Regex PathVersion = new Regex(
            @"^/api/v(?<version>\d+)(/|$)", RegexOptions.IgnoreCase);

        private const string SupportedHeader = "api-supported-versions";

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var path = request.RequestUri.AbsolutePath;
            var pathMatch = PathVersion.Match(path);
            string version = null;

            if (pathMatch.Success)
            {
                version = pathMatch.Groups["version"].Value;
            }
            else if (path.Equals("/api", StringComparison.OrdinalIgnoreCase)
                || path.StartsWith("/api/", StringComparison.OrdinalIgnoreCase))
            {
                version = ReadRequestedVersion(request);
                if (version != null && IsSupported(version))
                {
                    var builder = new UriBuilder(request.RequestUri)
                    {
                        Path = "/api/v" + version + path.Substring("/api".Length)
                    };
                    request.RequestUri = builder.Uri;
                }
            }

            if (version != null)
            {
                if (!IsSupported(version))
                {
                    return WithSupportedVersions(request.CreateResponse(HttpStatusCode.NotFound));
                }

                request.Properties["api-version"] = version;
            }

            var response = await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
            return WithSupportedVersions(response);
        }

        private static HttpResponseMessage WithSupportedVersions(HttpResponseMessage response)
        {
            if (!response.Headers.Contains(SupportedHeader))
            {
                response.Headers.Add(SupportedHeader,
                    ApiVersions.Supported.Select(version => version + ".0").ToArray());
            }
            return response;
        }

        private static string ReadRequestedVersion(HttpRequestMessage request)
        {
            var query = request.GetQueryNameValuePairs()
                .FirstOrDefault(pair => string.Equals(pair.Key, "api-version",
                    StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(query.Value))
            {
                return Normalize(query.Value);
            }

            IEnumerable<string> headerValues;
            if (request.Headers.TryGetValues("X-Api-Version", out headerValues))
            {
                return Normalize(headerValues.FirstOrDefault());
            }

            return null;
        }

        private static string Normalize(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            return value.Trim().TrimStart('v', 'V').Split('.')[0];
        }

        private static bool IsSupported(string version)
        {
            return ApiVersions.Supported.Contains(version);
        }
    }
}
