// Module: Program
// Purpose: configures services, middleware and API routes.
// Description: part of the appraisal portal API.
// Original Author: dhairya

using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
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
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using ServiceStack.Data;
using ServiceStack.OrmLite;
using ServiceStack.OrmLite.MySql;

const string CorsPolicy = "portal-web";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOptions<JwtOptions>()
    .BindConfiguration(JwtOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

var jwt = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
    ?? throw new InvalidOperationException("The Jwt configuration section is required.");
if (Encoding.UTF8.GetByteCount(jwt.Key) < 32)
{
    throw new InvalidOperationException("Jwt:Key must be at least 32 bytes for HS256.");
}
// Preserve JWT claim names so role policies read the same claims that login issues.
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
builder.Services.AddAuthorization(options => options.AddPolicy(
    Policies.Leads,
    policy => policy.RequireRole(
        nameof(EmployeeRole.TeamLead),
        nameof(EmployeeRole.ProjectLead),
        nameof(EmployeeRole.Architect))));

builder.Services.AddCors(options => options.AddPolicy(CorsPolicy, policy => policy
    .WithOrigins(builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [])
    .AllowAnyHeader()
    .AllowAnyMethod()
    .WithExposedHeaders(CorrelationIdMiddleware.HeaderName)));

// Keep writes and login attempts on separate limits because their traffic differs.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    // Emit a retry time only when the selected limiter can calculate one.
    options.OnRejected = (context, _) =>
    {
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
        {
            context.HttpContext.Response.Headers.RetryAfter =
                Math.Ceiling(retryAfter.TotalSeconds).ToString(CultureInfo.InvariantCulture);
        }

        return ValueTask.CompletedTask;
    };
    options.AddPolicy(RateLimits.Writes, context =>
    {
        var user = context.User.Identity?.Name;
        var partition = user ?? context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return RateLimitPartition.GetFixedWindowLimiter(partition, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 10,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        });
    });
    options.AddPolicy(RateLimits.Login, context =>
    {
        var partition = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return RateLimitPartition.GetSlidingWindowLimiter(partition, _ => new SlidingWindowRateLimiterOptions
        {
            PermitLimit = 5,
            Window = TimeSpan.FromMinutes(1),
            SegmentsPerWindow = 5,
            QueueLimit = 0
        });
    });
});
// -----------------------------------------------------------------------------

var connectionString = builder.Configuration.GetConnectionString("Portal")
    ?? throw new InvalidOperationException("ConnectionStrings:Portal is required.");
// The factory is shared; each database operation opens and disposes its own connection.
builder.Services.AddSingleton<IDbConnectionFactory>(
    new OrmLiteConnectionFactory(connectionString, MySqlConnectorDialect.Provider));
builder.Services.AddSingleton<DALCategory>();
builder.Services.AddScoped<CategoryHelper>();
builder.Services.AddScoped<BALCategory>();
builder.Services.AddScoped<DALPortal>();

builder.Services.AddScoped<PortalService>();
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<LockedPeriodEndpointFilter>();

// MVC and minimal APIs have separate JSON options, so configure both for enum names.
builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    // Keep automatic MVC validation errors in the same envelope as category errors.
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
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
    context.ProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier);
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();
builder.Services.Configure<ForwardedHeadersOptions>(options =>
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto);
// -----------------------------------------------------------------------------

var app = builder.Build();

// Create tables once at startup; sample rows are inserted only by the Development seed route.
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
// -----------------------------------------------------------------------------

// This must wrap the rest of the pipeline to format failures from middleware and endpoints.
app.UseExceptionHandler();
app.UseForwardedHeaders();
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseMiddleware<CorrelationIdMiddleware>();
// CORS must run before auth so browser preflight requests can complete anonymously.
app.UseCors(CorsPolicy);
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
// -----------------------------------------------------------------------------

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapHealthChecks("/health");

app.MapControllers();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapPortalEndpoints();

app.Run();
