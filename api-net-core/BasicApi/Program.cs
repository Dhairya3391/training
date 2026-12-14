// Module: application bootstrap
// Purpose: the minimal hosting model in one file — options, security,
//   dependency injection, JSON, pipeline order and endpoint mapping.
// Description: request flow is Kestrel -> middleware -> routing -> controller
//   or minimal endpoint -> DI services -> MySQL -> response back through the
//   same pipeline. See docs/guide.md for the topic-by-topic walkthrough.
// Original Author: dhairya

using System.Text;
using System.Text.Json.Serialization;
using BasicApi.BAL;
using BasicApi.DAL;
using BasicApi.Filters;
using BasicApi.Helpers;
using BasicApi.Middleware;
using BasicApi.Minimal;
using BasicApi.Models.POCO;
using BasicApi.Services;
using BasicApi.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using ServiceStack.Data;
using ServiceStack.OrmLite;
using ServiceStack.OrmLite.MySql;

const string CorsPolicy = "portal-web";

var builder = WebApplication.CreateBuilder(args);

// Options pattern: bind, validate, fail fast if Jwt config is broken.
builder.Services.AddOptions<JwtOptions>()
    .BindConfiguration(JwtOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

var jwt = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
    ?? throw new InvalidOperationException("The Jwt configuration section is required.");
if (jwt.Key.Length < 32)
{
    // shortcut: demo only; real deployments keep the signing key in env vars or user-secrets.
    throw new InvalidOperationException("Jwt:Key must be at least 32 characters.");
}

// Security: JWT bearer authentication, role policy, CORS.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            NameClaimType = "sub",
            RoleClaimType = "role",
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });
builder.Services.AddAuthorization(options =>
    options.AddPolicy(Policies.Leads, policy => policy.RequireRole(
        nameof(EmployeeRole.TeamLead),
        nameof(EmployeeRole.ProjectLead),
        nameof(EmployeeRole.Architect))));

builder.Services.AddCors(options => options.AddPolicy(CorsPolicy, policy => policy
    .WithOrigins(builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [])
    .AllowAnyHeader()
    .AllowAnyMethod()
    .WithExposedHeaders(CorrelationIdMiddleware.HeaderName)));

// Rate limiting: fixed window for writes, sliding window for login attempts.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = (context, _) =>
    {
        context.HttpContext.Response.Headers.RetryAfter = "60";
        return ValueTask.CompletedTask;
    };
    options.AddFixedWindowLimiter(RateLimits.Writes, limiter =>
    {
        limiter.PermitLimit = 10;
        limiter.Window = TimeSpan.FromMinutes(1);
        limiter.QueueLimit = 0;
    });
    options.AddSlidingWindowLimiter(RateLimits.Login, limiter =>
    {
        limiter.PermitLimit = 5;
        limiter.Window = TimeSpan.FromMinutes(1);
        limiter.SegmentsPerWindow = 5;
        limiter.QueueLimit = 0;
    });
});

// Data layer: MySqlConnector for DALCategory, OrmLite for point reads in BAL.
var connectionString = builder.Configuration.GetConnectionString("Portal")
    ?? throw new InvalidOperationException("ConnectionStrings:Portal is required.");
builder.Services.AddSingleton<IDbConnectionFactory>(
    new OrmLiteConnectionFactory(connectionString, MySqlConnectorDialect.Provider));
builder.Services.AddSingleton<DALCategory>();
builder.Services.AddScoped<CategoryHelper>();
builder.Services.AddScoped<BALCategory>();
builder.Services.AddScoped<DALPortal>();

// Portal data lives in MySQL, so the service and its DAL are scoped.
builder.Services.AddScoped<PortalService>();
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<LockedPeriodEndpointFilter>();

// DI lifetimes demo, see GET /api/v1/diagnostics/lifetimes.
builder.Services.AddTransient<TransientProbe>();
builder.Services.AddScoped<ScopedProbe>();
builder.Services.AddSingleton<SingletonProbe>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
// Controller model binding uses the Response envelope too, so the category
// endpoints never switch body shape between manual and automatic 400s.
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(entry => entry.Value?.Errors.Count > 0)
            .ToDictionary(
                entry => entry.Key,
                entry => entry.Value!.Errors
                    .Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage)
                        ? "Invalid value."
                        : error.ErrorMessage)
                    .ToArray());

        return new BadRequestObjectResult(Response.Fail("Validation failed.", errors));
    };
});
// Minimal APIs use a separate JsonOptions object; configure the same enum names.
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
    context.ProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier);
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

var app = builder.Build();

// Schema creation is a startup job, not a per-request job. Fail fast with a
// readable log if MySQL is not running (see docs/guide.md, Local database).
try
{
    using var scope = app.Services.CreateScope();
    await scope.ServiceProvider.GetRequiredService<DALCategory>().EnsureSchemaAsync();
    await scope.ServiceProvider.GetRequiredService<DALPortal>().EnsureSchemaAsync();
}
catch (Exception exception)
{
    app.Logger.LogCritical(exception, "MySQL is not reachable. Start it and check ConnectionStrings:Portal.");
    throw;
}

// Pipeline order: exceptions -> HSTS/HTTPS -> correlation/logging -> CORS ->
// authentication -> authorization -> rate limiter -> endpoint.
app.UseExceptionHandler();
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseCors(CorsPolicy);
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapHealthChecks("/health");

// Attribute routing for the API controllers; conventional routing for HomeController.
app.MapControllers();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

// Minimal API group: /api/v1/contributions and /api/v1/reviews.
app.MapPortalEndpoints();

app.Run();
