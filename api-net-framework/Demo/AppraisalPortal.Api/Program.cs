// Module: Demo entry point
// Purpose: run the Appraisal Portal API on ASP.NET Core (.NET 10)
// Description: controllers + JWT + CORS + exception handling + memory cache + API
//   versioning + OpenAPI/Scalar, all wired through the modern generic host and DI.
// Original Author: dhairya
// Run with: dotnet run --project api-net-framework/Demo/AppraisalPortal.Api

using System.Diagnostics;
using System.Text;
using System.Text.Json.Serialization;
using AppraisalPortal.Api;
using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:52341");

builder.Services
    .AddControllers(options => options.Filters.AddService<LoggingFilter>())
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()))
    .ConfigureApiBehaviorOptions(options =>
    {
        // [ApiController] already short-circuits invalid models; this keeps the demo's
        // { error, message, traceId } body instead of the default ProblemDetails shape.
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(entry => entry.Value?.Errors.Count > 0)
                .SelectMany(entry => entry.Value!.Errors)
                .Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage) ? error.Exception?.Message : error.ErrorMessage)
                .Where(message => !string.IsNullOrWhiteSpace(message));

            return new BadRequestObjectResult(new ApiError
            {
                Error = "validation_failed",
                Message = "Request validation failed: " + string.Join("; ", errors),
                TraceId = Activity.Current?.Id ?? context.HttpContext.TraceIdentifier
            });
        };
    });

builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddScoped<LoggingFilter>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy
        .WithOrigins("http://localhost:3000")
        .AllowAnyHeader()
        .AllowAnyMethod());
    options.AddPolicy("DemoCors", policy => policy
        .WithOrigins("http://localhost:3000")
        .WithMethods("GET")
        .AllowAnyHeader());
});

builder.Services.AddSingleton<JwtTokenService>();
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // Keep the raw JWT claim names (sub, employeeId, role, ...) instead of
        // mapping them to the long WS-Federation claim URIs.
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = JwtTokenService.Issuer,
            ValidateAudience = true,
            ValidAudience = JwtTokenService.Audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtTokenService.Secret)),
            RoleClaimType = JwtTokenService.RoleClaimType,
            ClockSkew = TimeSpan.FromMinutes(5)
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddMemoryCache();
builder.Services.AddSingleton<CacheService>();
builder.Services.AddSingleton<PortalRepository>();

// API versioning is provided by Asp.Versioning (the .NET 10 package).
// Controllers declare [ApiVersion("1.0")] / [ApiVersion("2.0")]; the reader below
// decides where the requested version comes from.
//
// Alternatives (pick the one that fits the client contract):
//   URL segment (used here): [Route("api/v{version:apiVersion}/contributions")]
//     -> /api/v1/contributions, /api/v2/contributions
//     -> needs UrlSegmentApiVersionReader below.
//   Query string (package default): [Route("api/contributions")]
//     -> /api/contributions?api-version=1.0  (QueryStringApiVersionReader)
//   Header: [Route("api/contributions")]
//     -> X-Api-Version: 1.0  (HeaderApiVersionReader)
//   Media type: [Route("api/contributions")]
//     -> Accept: application/json;v=1.0  (MediaTypeApiVersionReader)
//   Several schemes at once: ApiVersionReader.Combine(...) with any of the above.
//
// The route template never hard-codes v1/v2; only the [ApiVersion] attribute
// says which version a controller/action implements.
builder.Services
    .AddApiVersioning(options =>
    {
        options.DefaultApiVersion = new ApiVersion(1, 0);
        options.AssumeDefaultVersionWhenUnspecified = true;
        options.ReportApiVersions = true;
        options.ApiVersionReader = new UrlSegmentApiVersionReader();
    })
    .AddMvc()
    .AddApiExplorer(options =>
    {
        options.GroupNameFormat = "'v'VVV";
        options.SubstituteApiVersionInUrl = true;
    })
    .AddOpenApi(options =>
    {
        options.Document.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
        options.Document.AddOperationTransformer<BearerSecuritySchemeTransformer>();
    });

var app = builder.Build();

// Create the demo tables and seed the four users + two contributions on first run.
await app.Services.GetRequiredService<PortalRepository>().InitializeAsync();

app.UseExceptionHandler();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// One OpenAPI document per API version, plus Scalar as the interactive UI.
app.MapOpenApi().WithDocumentPerVersion();

app.MapScalarApiReference(options =>
{
    // Scalar ASP.NET integration expects document paths relative to app root.
    // Using just the filename (without /openapi/ prefix) avoids double-prefix issues.
    options.AddDocument("v1", "v1");
    options.AddDocument("v2", "v2");
});;

// Landing page: send the bare origin to the interactive docs.
app.MapGet("/", () => Results.Redirect("/scalar/")).ExcludeFromDescription();
app.MapGet("/favicon.ico", () => Results.NoContent()).ExcludeFromDescription();

// Keep the old demo links working after the Swashbuckle -> OpenAPI/Scalar move.
app.MapGet("/swagger", () => Results.Redirect("/scalar/")).ExcludeFromDescription();
app.MapGet("/swagger.html", () => Results.Redirect("/scalar/")).ExcludeFromDescription();
app.MapGet("/swagger/docs/{version}", (string version) => Results.Redirect($"/openapi/{version}.json")).ExcludeFromDescription();

app.Run();
