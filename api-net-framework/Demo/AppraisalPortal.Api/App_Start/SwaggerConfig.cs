// Module: OpenAPI documentation for the Web API 2 demo
// Purpose: Swashbuckle 5.x (Swagger 2.0) replaces Core's built-in OpenAPI + Scalar.
//          Two per-version documents: /swagger/docs/v1 and /swagger/docs/v2.
// Original Author: dhairya

using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Description;
using Swashbuckle.Application;
using Swashbuckle.Swagger;

namespace AppraisalPortal.Api
{
    public static class SwaggerConfig
    {
        public static void Register(HttpConfiguration config)
        {
            config.EnableSwagger(c =>
            {
                // One document per API version. The resolver filters ApiDescriptions
                // by the literal v1/v2 segment in their route template.
                c.MultipleApiVersions(
                    (apiDescription, version) => (apiDescription.RelativePath ?? string.Empty).Contains(version),
                    versions =>
                    {
                        versions.Version("v1", "Appraisal Portal API v1");
                        versions.Version("v2", "Appraisal Portal API v2");
                    });

                c.ResolveConflictingActions(descriptions => descriptions.First());
                c.DescribeAllEnumsAsStrings();

                // Swagger 2.0 has no HTTP bearer scheme; the standard workaround is
                // an apiKey header. The operation filter marks protected operations.
                c.ApiKey("Bearer")
                    .Description("Paste the JWT returned by POST /api/v1/auth/login.")
                    .Name("Authorization")
                    .In("header");
                c.OperationFilter<BearerSecurityOperationFilter>();
            })
            .EnableSwaggerUi(c =>
            {
                // Dropdown so the presenter can switch between v1 and v2 documents.
                c.EnableDiscoveryUrlSelector();
            });
        }
    }

    /// <summary>Adds the Bearer requirement to every operation except [AllowAnonymous].</summary>
    public class BearerSecurityOperationFilter : IOperationFilter
    {
        public void Apply(Operation operation, SchemaRegistry schemaRegistry, ApiDescription apiDescription)
        {
            var action = apiDescription.ActionDescriptor;
            var isAnonymous = action.GetCustomAttributes<AllowAnonymousAttribute>().Any()
                || action.ControllerDescriptor
                    .GetCustomAttributes<AllowAnonymousAttribute>().Any();

            if (!isAnonymous)
            {
                operation.security = new List<IDictionary<string, IEnumerable<string>>>
                {
                    new Dictionary<string, IEnumerable<string>>
                    {
                        { "Bearer", new string[0] }
                    }
                };
            }
        }
    }
}
