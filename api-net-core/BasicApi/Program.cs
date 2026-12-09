using System.Text;
using System.Text.Json.Serialization;
using BasicApi.Filters;
using BasicApi.Json;
using BasicApi.Middleware;
using BasicApi.Models;
using BasicApi.Services;
using BasicApi.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;

const string CorsPolicy = "portal-web";

var builder = WebApplication.CreateBuilder(args);

// Request/response flow: Kestrel -> middleware pipeline -> routing -> controller ->
// services -> JSON response back through the pipeline.

// Options pattern: bind, validate, fail fast if the configuration is broken.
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
    .AllowAnyMethod()));

// Rate limiting: fixed window for writes, sliding window for login attempts.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddFixedWindowLimiter(RateLimits.Writes, limiter =>
    {
        limiter.PermitLimit = 10;
        limiter.Window = TimeSpan.FromMinutes(1);
    });
    options.AddSlidingWindowLimiter(RateLimits.Login, limiter =>
    {
        limiter.PermitLimit = 5;
        limiter.Window = TimeSpan.FromMinutes(1);
        limiter.SegmentsPerWindow = 5;
    });
});

// Traditional layering: singleton data service, scoped token/filter services.
builder.Services.AddSingleton<PortalService>();
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<LockedPeriodFilter>();

// DI lifetimes demo, see GET /api/v1/diagnostics/lifetimes.
builder.Services.AddTransient<TransientProbe>();
builder.Services.AddScoped<ScopedProbe>();
builder.Services.AddSingleton<SingletonProbe>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        // Source-generated metadata first; reflection remains as the fallback.
        options.JsonSerializerOptions.TypeInfoResolverChain.Insert(0, PortalJsonContext.Default);
    });

builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

var app = builder.Build();

// Pipeline order: exceptions -> correlation/logging -> CORS -> auth -> rate limit.

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseCors(CorsPolicy);
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Attribute routing for the API controllers; conventional routing for HomeController.
app.MapControllers();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
