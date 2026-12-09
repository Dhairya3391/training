// Module: Web API configuration (OWIN startup counterpart of Program.cs)
// Purpose: register routes, JSON formatters, CORS, filters, versioning and Swagger.
// Original Author: dhairya

using System.Net.Http.Formatting;
using System.Web.Http;
using System.Web.Http.Cors;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;

namespace AppraisalPortal.Api
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Web API 2 uses Json.NET by default. camelCase matches the contract the
            // Postman collection was written against; enums are serialized as names.
            var json = config.Formatters.JsonFormatter;
            json.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
            json.SerializerSettings.Converters.Add(new StringEnumConverter());
            config.Formatters.Remove(config.Formatters.XmlFormatter);

            // CORS is an attribute-based Web API filter here (not Core middleware).
            // The default policy allows the frontend origin; [EnableCors(...)] on
            // /api/v1/demo/cors narrows it to GET-only for that one action.
            config.EnableCors(new EnableCorsAttribute("http://localhost:3000", "*", "*"));

            // Cross-cutting concerns run once, globally - never in each controller.
            config.Filters.Add(new LoggingFilter());
            config.Filters.Add(new ApiExceptionFilter());
            config.Filters.Add(new ModelValidationFilter());

            // Versioning: Web API 2 has no Asp.Versioning package, so routes carry
            // v1/v2 literally. The handler also accepts ?api-version= and
            // X-Api-Version, discovers the declared versions and advertises them.
            config.MessageHandlers.Add(new ApiVersionMessageHandler());
            config.IncludeErrorDetailPolicy = IncludeErrorDetailPolicy.Never;

            config.MapHttpAttributeRoutes();
            config.Routes.MapHttpRoute("DefaultApi", "api/{controller}/{id}", new { id = RouteParameter.Optional });

            SwaggerConfig.Register(config);
        }
    }
}
