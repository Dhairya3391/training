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
                // One document per API version. The versions come from the same
                // [ApiVersion] metadata the handler uses, so adding a controller is
                // enough to get a new document.
                c.MultipleApiVersions(
                    (apiDescription, version) => (apiDescription.RelativePath ?? string.Empty).Contains(version),
                    versions =>
                    {
                        foreach (var version in ApiVersions.Supported)
                        {
                            versions.Version("v" + version, "Appraisal Portal API v" + version);
                        }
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
                c.OperationFilter<FileUploadOperationFilter>();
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

    /// <summary>
    /// Swagger 2.0 cannot infer a multipart body from a Web API action that reads
    /// Request.Content directly. Add the file field so Swagger UI can upload.
    /// </summary>
    public class FileUploadOperationFilter : IOperationFilter
    {
        public void Apply(Operation operation, SchemaRegistry schemaRegistry, ApiDescription apiDescription)
        {
            var action = apiDescription.ActionDescriptor;
            if (action.ControllerDescriptor.ControllerName != "Files" || action.ActionName != "Upload")
            {
                return;
            }

            operation.consumes = new List<string> { "multipart/form-data" };
            operation.parameters = new List<Parameter>
            {
                new Parameter
                {
                    name = "file",
                    @in = "formData",
                    required = true,
                    type = "file",
                    description = "Evidence file (.pdf, .png, .jpg, .jpeg, .txt; max 3 MB)."
                }
            };
        }
    }
}
