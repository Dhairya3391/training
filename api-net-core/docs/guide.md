# Basic API (.NET Core) — Guide

Module focus: the modern **ASP.NET Core** API layer for the Appraisal Portal —
the minimal hosting model, middleware, dependency injection, routing, minimal
APIs, JWT/CORS security, rate limiting, endpoint filters, `System.Text.Json`,
logging, AOT/performance notes, and publishing on IIS or Linux.

The demo lives in `BasicApi/` and targets **.NET 10**. It deliberately shows two
styles side by side:

- **Controllers + layers** for category CRUD:
  `CLCategoryController -> BALCategory -> DALCategory` with DTO/POCO models,
  ORMLite point reads, MySqlConnector SQL, and the
  `ValidateBeforePresave -> Presave -> ValidateBeforeSave -> Save -> AfterSave`
  pipeline.
- **Minimal APIs** for contributions and reviews: `MapGet`/`MapPost`, typed
  results, endpoint filters, validation and rate limiting.

All portal data — categories, users, contributions and reviews — is in MySQL.
The CL/BAL/DAL layers use ORMLite for point reads and MySqlConnector for the
explicit SQL, so both seams are exercised end to end.

## How to run

### 1. MySQL

The API connects to the same local database as the .NET Framework module:

```text
Server=127.0.0.1;Port=3306;Database=appraisal_portal_demo;
User ID=appraisal;Password=Appraisal#2026;SslMode=Preferred
```

Create the database and least-privilege demo user once:

```bash
mysql -h 127.0.0.1 -P 3306 -u root -p < api-net-core/db/setup-mysql.sql
```

`DALCategory.EnsureSchemaAsync()` and `DALPortal.EnsureSchemaAsync()` run at
startup and create `categories`, `category_audit`, `users`, `contributions` and
`reviews`, then seed demo rows when each table is empty. All keys are int
auto-increment (`1, 2, 3 …`); there are no GUIDs.

### 2. Build and run

```bash
dotnet build api-net-core/BasicApi/BasicApi.csproj
dotnet run --project api-net-core/BasicApi/BasicApi.csproj
```

The HTTP profile pins `http://localhost:5025` (see
`BasicApi/Properties/launchSettings.json`). If `ConnectionStrings:Portal` is
wrong the app fails at startup with a critical log instead of failing on the
first request.

### 3. URLs

| URL | What |
| --- | --- |
| `http://localhost:5025/` | conventional route -> `HomeController.Index` |
| `http://localhost:5025/health` | health probe for IIS/nginx/systemd |
| `http://localhost:5025/openapi/v1.json` | OpenAPI document (Development only) |
| `http://localhost:5025/scalar/v1` | interactive Scalar UI (Development only) |
| `http://localhost:5025/api/v1/categories` | layered category CRUD (JWT) |
| `http://localhost:5025/api/v1/contributions` | minimal API (JWT) |
| `http://localhost:5025/api/v1/reviews` | minimal API (JWT) |
| `http://localhost:5025/api/v1/diagnostics/*` | DI/JSON probes |

Demo users: `jr`, `sr`, `tl`, `pl` — password `pass123`.

## Topic map

| Training sheet | Code / doc | File |
| --- | --- | --- |
| Intro — .NET Core, request/response | bootstrap comments, request flow below | `Program.cs` |
| Security — CORS | named policy + exposed correlation header | `Program.cs` |
| Security — AuthN/AuthZ/JWT | JWT bearer, role policy, login token | `Program.cs`, `Services/TokenService.cs` |
| Foundations — project structure | minimal hosting, appsettings, environments | `Program.cs`, `appsettings*.json` |
| Foundations — middleware | order, built-in, custom correlation middleware | `Program.cs`, `Middleware/CorrelationIdMiddleware.cs` |
| Foundations — DI | transient/scoped/singleton probes, options pattern | `Services/LifetimeProbes.cs`, `Settings/JwtOptions.cs` |
| Foundations — routing | conventional + attribute + minimal, route constraints | `Controllers/HomeController.cs`, `Controllers/*Controller.cs`, `Minimal/PortalEndpoints.cs` |
| Minimal APIs | MapGet/MapPost, binding, validation, filters, problem details | `Minimal/PortalEndpoints.cs` |
| HTTP — rate limiting | fixed-window writes, sliding-window login | `Program.cs` |
| HTTP — endpoint filters | validation + locked-period filters | `Filters/*EndpointFilter.cs` |
| Runtime/perf | AOT, trimming, PGO, benchmarks | `deployment.md` |
| JSON | serialization, polymorphism, Utf8JsonReader/Writer | `Program.cs`, `Models/DTO/PortalEvents.cs`, `Controllers/DiagnosticsController.cs` |
| Tools — OpenAPI/Scalar | generated document + interactive UI in Development | `Program.cs` |
| Logging | ILogger, providers, structured logs, correlation IDs | `Middleware/CorrelationIdMiddleware.cs`, `appsettings*.json` |
| Publish | IIS, Linux, nginx, systemd | `deployment.md` |
| Layered project | CL/BAL/DAL + DTO/POCO + save pipeline + Response | `Controllers/CLCategoryController.cs`, `BAL/BALCategory.cs`, `DAL/DALCategory.cs`, `Helpers/*` |

## 1. Introduction (2 WH)

### 1.1 .NET Core / .NET 10

- Cross-platform, side-by-side runtime, open source, ships on a fast cadence.
- One programming model for web, console, background services and APIs.
- `Microsoft.NET.Sdk.Web` gives you Kestrel, configuration, logging, DI and
  middleware without a `Global.asax` or `Web.config`.
- The Framework module (`api-net-framework/`) uses `net48`, IIS/OWIN and
  `Web.config`. This module uses `net10.0`, Kestrel and `Program.cs`.

### 1.2 How a request flows

```text
client
  -> Kestrel (HTTP/1.1, HTTP/2, HTTPS)
  -> middleware pipeline (exception handler, HTTPS, correlation, CORS,
     authentication, authorization, rate limiter)
  -> routing (controller route, attribute route or minimal endpoint)
  -> model binding + validation
  -> endpoint/controller
  -> DI services (BAL -> DAL -> MySQL)
  -> result serialization (System.Text.Json)
  -> response headers/body back through the same middleware
  -> Kestrel
```

`CorrelationIdMiddleware` makes the flow visible: send
`X-Correlation-ID: demo-1` and the same value comes back on the response while
the structured log line for the request carries it in the log scope. For the
same data as JSON, call `GET /api/v1/diagnostics/request`.

### 1.3 Integrated pipeline

ASP.NET Core has one pipeline. MVC, minimal APIs, static files, health checks
and WebSockets all sit behind the same middleware. That is why CORS, JWT and
rate limiting are configured once in `Program.cs` instead of per controller.

### 1.4 Viva points

- *Framework vs Core hosting?* `Global.asax`/`Web.config`/IIS vs
  `Program.cs`/Kestrel/self-hosted.
- *What is the minimal hosting model?* Top-level statements + `WebApplication`
  replace `Startup.ConfigureServices` and `Startup.Configure`.
- *Where does the response leave the app?* Kestrel writes it; middleware runs
  in reverse order on the way out.

## 2. Security (3 WH)

### 2.1 CORS

Browsers block cross-origin JavaScript unless the server allows it. A
non-simple request first sends an `OPTIONS` preflight; the server answers with
`Access-Control-Allow-Origin`, `-Methods` and `-Headers`.

The demo uses a named policy from configuration:

```csharp
builder.Services.AddCors(options => options.AddPolicy(CorsPolicy, policy => policy
    .WithOrigins(builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [])
    .AllowAnyHeader()
    .AllowAnyMethod()
    .WithExposedHeaders(CorrelationIdMiddleware.HeaderName)));
```

`app.UseCors(CorsPolicy)` must run **before** authentication so preflight
requests do not require a token. A disallowed origin gets no allow-origin
header and the browser blocks the response.

### 2.2 Authentication vs authorization

- **Authentication** answers *who are you?*: `POST /api/v1/auth/login` returns
  a signed JWT.
- **Authorization** answers *what may you do?*: `[Authorize]`,
  `.RequireAuthorization()` and the `Leads` policy read the `role` claim.

The demo returns 401 when no/invalid token is present and 403 when the token is
valid but the role is not allowed. Category writes require
`TeamLead`, `ProjectLead` or `Architect`; category reads allow any signed-in
user.

### 2.3 JWT

- Shape: `header.payload.signature`, HMAC-SHA256 in this demo.
- Claims issued by `TokenService`: `sub`, `displayName`, `role`.
- Validation: issuer, audience, lifetime, signing key, 30-second clock skew.
- `MapInboundClaims = false` and `NameClaimType = "sub"` /
  `RoleClaimType = "role"` keep the claim names stable (the Core equivalent of
  clearing the Framework claim map).
- The signing key is configuration (`Jwt:Key`), not code. Development has a
  local key; production must use an environment variable or secret store.

Flow: login -> token -> `Authorization: Bearer <token>` -> JWT middleware ->
`ClaimsPrincipal` -> policy -> endpoint.

### 2.4 Demo

```bash
# no token -> 401
curl -i http://localhost:5025/api/v1/categories

# login and save the token
TOKEN=$(curl -s -X POST http://localhost:5025/api/v1/auth/login \
  -H 'Content-Type: application/json' \
  -d '{"username":"tl","password":"pass123"}' | jq -r .token)

# read as any signed-in user
curl http://localhost:5025/api/v1/categories -H "Authorization: Bearer $TOKEN"

# write as a lead -> 201
curl -X POST http://localhost:5025/api/v1/categories \
  -H "Authorization: Bearer $TOKEN" -H 'Content-Type: application/json' \
  -d '{"name":"Demo","displayOrder":70}'

# login as jr and try the same write -> 403
```

### 2.5 Viva points

- *CORS vs JWT?* CORS is a browser policy; JWT is application authentication.
- *401 vs 403?* Not authenticated vs authenticated but not allowed.
- *Where is the token validated?* In the JWT bearer handler, before
  authorization and the endpoint.
- *Refresh tokens?* Not in the demo; short-lived token + re-login.

## 3. Foundations (17 WH total)

### 3.1 Project structure and the minimal hosting model

`Program.cs` is the whole boot sequence:

1. `WebApplication.CreateBuilder(args)` — configuration, logging, DI, Kestrel.
2. Register options, authentication, authorization, CORS, rate limiting, JSON,
   ProblemDetails, OpenAPI, health checks.
3. Register application services (singletons, scoped, transient).
4. `builder.Build()`.
5. Create the category schema once.
6. Build the middleware pipeline.
7. Map controllers, the conventional route and the minimal API group.
8. `app.Run()`.

Configuration is layered:

| File | Purpose |
| --- | --- |
| `appsettings.json` | defaults for every environment |
| `appsettings.Development.json` | local JWT key, verbose logging |
| `appsettings.Production.json` | JSON console logs, warnings only |
| environment variables | production secrets, e.g. `Jwt__Key`, `ConnectionStrings__Portal` |
| command line | highest priority, useful in containers |

`ASPNETCORE_ENVIRONMENT` selects the environment. `app.Environment.IsDevelopment()`
controls the OpenAPI document and HSTS. No secrets belong in the checked-in
Production file.

### 3.2 Middleware

Order in the demo:

```text
UseExceptionHandler          -> catches everything below
UseHsts (non-dev)            -> HTTPS strict transport
UseHttpsRedirection          -> HTTP -> HTTPS
CorrelationIdMiddleware      -> trace id + structured request log
UseCors                      -> answers preflight before auth
UseAuthentication            -> validates the JWT
UseAuthorization             -> applies policies
UseRateLimiter               -> 429 before the endpoint
routing / endpoints
```

Built-in middleware used: exception handler, HSTS, HTTPS redirection, CORS,
authentication, authorization, rate limiter, health checks, OpenAPI.

Custom middleware: `CorrelationIdMiddleware` reads or creates
`X-Correlation-ID`, puts it in `HttpContext.TraceIdentifier`, echoes it on the
response, opens a log scope and logs method/path/status/elapsed time.

### 3.3 Dependency injection

| Lifetime | Instance | Demo |
| --- | --- | --- |
| Transient | every resolve | two `TransientProbe`s in one request differ |
| Scoped | one per request | same `ScopedProbe` inside a request, new next request |
| Singleton | one per process | `SingletonProbe` keeps the same id; empty tables in the next request |

`GET /api/v1/diagnostics/lifetimes` returns the three ids; call it twice and
compare.

Options pattern: `JwtOptions` is bound to the `Jwt` section, validated with data
annotations, and `ValidateOnStart()` makes a broken config fail immediately.

### 3.4 Routing and endpoints

- **Conventional routing**: `HomeController.Index` via
  `{controller=Home}/{action=Index}/{id?}` — `/`, `/Home` and `/Home/Index`.
- **Attribute routing**: `[Route("api/v1/auth")]`,
  `[Route("api/v1/categories")]`.
- **Minimal routing**: `app.MapGet("/api/v1/contributions", ...)` inside a
  `MapGroup("/api/v1")`.
- **Constraints**: `{id:int:min(1)}` rejects `/abc` and `/0` before the action
  runs. Query and route binding are automatic; `[FromQuery]` is used for
  clarity.

### 3.5 Viva points

- *Why does middleware order matter?* Each component only sees requests after
  the ones above it; exception handling must be outermost.
- *Singleton vs scoped?* Shared process state vs per-request state.
- *Why validate options at startup?* Fail fast instead of a runtime 500.
- *Attribute vs conventional?* Explicit resource routes vs a shared pattern.

## 4. Minimal APIs (4 WH)

`Minimal/PortalEndpoints.cs` implements contributions and reviews:

- `MapGet` / `MapPost` / `MapDelete` with route constraints.
- Binding from route (`id`), query (`developer`, `quarter`), body
  (`dtoContribution`) and DI (`PortalService`, `ClaimsPrincipal`).
- `ValidationEndpointFilter<T>` runs data annotations and returns a standard
  400 `ValidationProblem`.
- `LockedPeriodEndpointFilter` returns 400 for an unknown period and 409 for a
  locked one, before the handler runs.
- `Results.Ok`, `Results.Created`, `Results.NoContent`, `Results.Problem`,
  `Results.ValidationProblem` are the typed results.
- `.RequireAuthorization()`, `.RequireAuthorization(Policies.Leads)` and
  `.RequireRateLimiting(RateLimits.Writes)` attach cross-cutting behaviour to
  the endpoint instead of repeating it in the handler.

The reviewer is never taken from the request body: it comes from
`ClaimsPrincipal.Identity.Name`, so a client cannot impersonate someone else.

### 4.1 Demo

```bash
# list
curl http://localhost:5025/api/v1/contributions \
  -H "Authorization: Bearer $TOKEN"

# create -> 201 + Location
curl -i -X POST http://localhost:5025/api/v1/contributions \
  -H "Authorization: Bearer $TOKEN" -H 'Content-Type: application/json' \
  -d '{"developer":"ajay","type":"Testing","effort":2.0,"workDate":"2026-06-10"}'

# validation -> 400 with field errors
curl -X POST http://localhost:5025/api/v1/contributions \
  -H "Authorization: Bearer $TOKEN" -H 'Content-Type: application/json' \
  -d '{"developer":"x","effort":0}'

# locked period -> 409
curl -X POST http://localhost:5025/api/v1/reviews \
  -H "Authorization: Bearer $TOKEN" -H 'Content-Type: application/json' \
  -d '{"toUser":"sr","direction":"Upward","rating":4,"period":"Q4 FY26"}'
```

### 4.2 OpenAPI and Scalar

`AddOpenApi()` generates `/openapi/v1.json` in Development. 
`MapScalarApiReference()` serves an interactive UI at `/scalar/v1`, also
Development-only. The document includes controller routes, minimal endpoints,
the JWT bearer scheme and problem-details responses.

## 5. Rate limiting and endpoint filters (4 WH)

### 5.1 Built-in policies

| Policy | Algorithm | Limit | Used on |
| --- | --- | --- | --- |
| `writes` | fixed window | 10 requests / 1 minute | POST contributions, POST reviews |
| `login` | sliding window | 5 requests / 1 minute, 5 segments | POST auth/login |

Rejected requests get **429** and `Retry-After: 60`. The limiter runs after
authentication/authorization and before the endpoint.

### 5.2 Endpoint filter pipeline

```text
route match
  -> ValidationEndpointFilter<dtoContribution>
  -> LockedPeriodEndpointFilter (reviews only)
  -> handler
```

Filters can short-circuit with any `IResult`; otherwise `next(context)` runs
the rest of the pipeline. They are activated through DI, so
`LockedPeriodEndpointFilter` can take `PortalService`.

## 6. Runtime and performance (1 WH)

The demo runs on the normal JIT. The full publish/AOT walkthrough is in
`deployment.md`; the short version:

- **Tiered compilation + dynamic PGO** are on by default in .NET 8+. Leave them
  on unless profiling says otherwise.
- **ReadyToRun** precompiles IL to native code at publish time: faster startup,
  larger binary.
- **Trimming** removes unused IL. `TrimMode=partial` is the compatible mode;
  `full` needs a trim-clean app and warnings resolved.
- **NativeAOT** compiles ahead of time with no JIT: small, fast startup, but no
  dynamic loading, reflection-heavy libraries must be checked, and build time
  is much longer. ASP.NET Core supports it for minimal APIs; MVC/JWT/OpenAPI
  reflection needs verification.
- **Benchmarks** belong in a separate BenchmarkDotNet console project run in
  Release, with `dotnet-counters`/`dotnet-trace` for the running app and
  `wrk`/`bombardier` for load.

The demo uses reflection-based JSON, so AOT/trimming would need source-generated
metadata added before publishing. `Response` also has an `object? Data` member;
full AOT would need that generalized or split into typed responses.

## 7. System.Text.Json (2 WH)

### 7.1 Source generation

A `JsonSerializerContext` (`[JsonSerializable]` per type) generates the
serialization metadata at compile time instead of using reflection:

```csharp
options.JsonSerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonContext.Default);
```

That removes runtime reflection, which is what trimming and NativeAOT require.
This demo does **not** use one: every response type would have to be listed,
and reflection is enabled in `BasicApi.csproj`
(`JsonSerializerIsReflectionEnabledByDefault=true`). Add it when you move to a
trimmed/AOT publish.

### 7.2 Polymorphism

`Models/DTO/PortalEvents.cs` uses:

```csharp
[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(ContributionEvent), "contribution")]
[JsonDerivedType(typeof(ReviewEvent), "review")]
public abstract class PortalEvent
{
    protected PortalEvent(DateOnly occurredOn) => OccurredOn = occurredOn;
    public DateOnly OccurredOn { get; init; }
}
```

`GET /api/v1/diagnostics/events` returns one list with both shapes and a `kind`
discriminator. The string-enum converter configured in `Program.cs` also turns
`ContributionType` and `ReviewDirection` into names instead of numbers.

### 7.3 Utf8JsonReader / Utf8JsonWriter

- `GET /api/v1/diagnostics/json/stream` writes JSON directly to the response
  body with `Utf8JsonWriter`, without building an intermediate object graph.
- `POST /api/v1/diagnostics/json/scan` reads the raw request body with
  `Utf8JsonReader` and counts tokens/properties/arrays/strings without
  deserializing. Invalid JSON returns 400.

The reader is a `ref struct` over UTF-8 bytes; the writer writes UTF-8 directly,
which is why both are allocation-friendly.

## 8. Logging and metrics (3 WH)

- `ILogger<T>` is injected by the framework; no logging setup code per class.
- Providers: console (JSON formatter in Production), debug, and any provider
  you add (Seq, Application Insights, OpenTelemetry). `appsettings*.json`
  controls levels per namespace.
- Structured logging: `CorrelationIdMiddleware` logs method/path/status/elapsed
  as named properties, not string concatenation. The production console
  formatter is JSON, so those properties become searchable fields.
- Correlation ID: accepted from `X-Correlation-ID` or generated from
  `TraceIdentifier`, echoed to the client, and added to the log scope.
- ProblemDetails adds the same trace id via `CustomizeProblemDetails`, so a
  client error body and the server log can be matched.
- Metrics are not wired in this demo; `System.Diagnostics.Metrics` /
  `Meter` + OpenTelemetry is the next step. `dotnet-counters` can already read
  the built-in ASP.NET Core meters.

## 9. Publish on IIS or Linux (3 WH)

See **`deployment.md`** for the full commands and configs. Summary:

- **Linux**: `dotnet publish -c Release -r linux-x64 --self-contained true`,
  copy to `/srv/basicapi`, run under `systemd` with
  `ASPNETCORE_URLS=http://127.0.0.1:5000`, and put **nginx** in front for TLS,
  gzip and buffering. Set `Jwt__Key` and `ConnectionStrings__Portal` as
  environment variables.
- **IIS**: install the **.NET 10 Hosting Bundle**, publish, point an IIS site
  at the publish folder, app pool = **No Managed Code**, and let
  `AspNetCoreModuleV2` host the app. `web.config` is generated on publish.
- **Health**: `/health` is the probe for IIS/nginx/systemd/load balancers.
- **Production config**: `ASPNETCORE_ENVIRONMENT=Production`, JSON console logs,
  HSTS, HTTPS, no dev JWT key in source control.

## 10. Layered project structure (CL -> BAL -> DAL)

```text
Controllers/
  CLCategoryController.cs     request/response only
BAL/
  BALCategory.cs               rules, flow, OrmLite point reads
DAL/
  DALCategory.cs               explicit SQL, MySqlConnector
Models/
  DTO/                        anything crossing the HTTP boundary
    dtoCategory.cs            request shape + annotations
    dtoContribution.cs        request shape + annotations
    dtoReview.cs              request shape + annotations
    dtoLogin.cs               request shape + annotations
    *Response.cs, AppInfo.cs, RequestInfo.cs, PortalEvents.cs
  POCO/                       entities + enums (the stored shapes)
    Category.cs               table shape + OrmLite attributes
    Contribution.cs, Review.cs, ReviewPeriod.cs, PortalUser.cs
    EmployeeRole.cs, ContributionType.cs, ReviewDirection.cs
Helpers/
  CategoryHelper.cs           validate/presave/save/delete/after-save
  Response.cs                 IsError / Message / Data
```

### 10.1 Category request flow

```text
POST /api/v1/categories
  -> CLCategoryController.Create(dtoCategory)
  -> BALCategory.SaveAsync
       ValidateBeforePresave(dto)      data annotations on the DTO
       Presave(dto)                    DTO -> Category POCO, trim + UTC stamps
       ValidateBeforeSave(poco)        data annotations on the POCO
       NameExistsAsync(...)            OrmLite unique-name check -> 409
       SaveAsync(poco)                 DALCategory INSERT or UPDATE
       AfterSaveAsync(poco, "Insert")  category_audit row
  -> Response(IsError, Message, Data) + HTTP 201
```

Delete is the same shape: find -> `DeleteAsync` -> audit row -> 204.

`CategoryResult` carries the `Response` and the HTTP status, so the controller
is a two-line mapping and the BAL knows nothing about `ActionResult`.

### 10.2 ORMLite and MySqlConnector

Both run over the same MySQL database:

- **OrmLite** (`ServiceStack.OrmLite.MySqlConnector`) handles point reads and
  the unique-name check in `BALCategory`. `Category` carries the table mapping
  attributes (`[Alias]`, `[PrimaryKey]`, `[AutoIncrement]`).
- **MySqlConnector** handles the explicit SQL in `DALCategory` (list, insert,
  update, delete, audit) and all of `DALPortal` (users, contributions, reviews).
  Every value is a parameter; no string concatenation.

### 10.2.1 Portal tables

| Table | Key | Notes |
| --- | --- | --- |
| `users` | int auto-increment | `Username` unique, `PasswordHash` (SHA-256, demo only), `Role` int |
| `contributions` | int auto-increment | `Quarter` is derived from `WorkDate` by `PortalService` |
| `reviews` | int auto-increment | `FromUser` comes from the JWT, never the body |

`PortalService` is **scoped**: one DB-backed service per request. Review periods
stay configuration (`ReviewPeriod`), because they are fixed windows rather than
user data.

This is a teaching split, not a law: a real project would pick one style per
team, or use OrmLite for CRUD and hand-written SQL for reporting.

### 10.3 Response envelope

```json
{
  "isError": false,
  "message": "6 categories.",
  "data": [ { "id": 1, "name": "Development" } ]
}
```

Validation failures keep the same shape:

```json
{
  "isError": true,
  "message": "Validation failed.",
  "data": { "Name": ["The field Name must be a string ..."] }
}
```

`Program.cs` also configures `InvalidModelStateResponseFactory` so automatic
controller validation returns this envelope instead of a different body.

### 10.4 Demo (lead token required for writes)

```bash
# list active categories
curl http://localhost:5025/api/v1/categories -H "Authorization: Bearer $TOKEN"

# create
curl -i -X POST http://localhost:5025/api/v1/categories \
  -H "Authorization: Bearer $TOKEN" -H 'Content-Type: application/json' \
  -d '{"name":"Demo","description":"smoke test","displayOrder":70,"isActive":true}'

# duplicate name -> 409
# use the id from the Location header
ID=7

# update -> 200
curl -X PUT http://localhost:5025/api/v1/categories/$ID \
  -H "Authorization: Bearer $TOKEN" -H 'Content-Type: application/json' \
  -d '{"name":"Demo","displayOrder":75,"isActive":false}'

# show inactive too -> ?includeInactive=true
# delete -> 204
curl -i -X DELETE http://localhost:5025/api/v1/categories/$ID \
  -H "Authorization: Bearer $TOKEN"
```

## 11. Endpoint table

| Method | Route | Auth | Purpose |
| --- | --- | --- | --- |
| GET | `/` | - | conventional route, app/environment info |
| GET | `/health` | - | health probe |
| GET | `/openapi/v1.json` | - | OpenAPI (Development) |
| GET | `/scalar/v1` | - | Scalar UI (Development) |
| POST | `/api/v1/auth/login` | anonymous + login limit | issue JWT |
| GET | `/api/v1/auth/me` | JWT | current user claims |
| GET | `/api/v1/categories` | JWT | list categories |
| GET | `/api/v1/categories/{id:int:min(1)}` | JWT | one category |
| POST | `/api/v1/categories` | JWT + lead | create category |
| PUT | `/api/v1/categories/{id:int:min(1)}` | JWT + lead | update category |
| DELETE | `/api/v1/categories/{id:int:min(1)}` | JWT + lead | delete category |
| GET | `/api/v1/ping` | anonymous | minimal API probe |
| GET | `/api/v1/contributions` | JWT | list/filter contributions |
| GET | `/api/v1/contributions/{id:int:min(1)}` | JWT | one contribution |
| POST | `/api/v1/contributions` | JWT + write limit | create contribution |
| DELETE | `/api/v1/contributions/{id:int:min(1)}` | JWT + lead | delete contribution |
| GET | `/api/v1/reviews` | JWT | list reviews |
| GET | `/api/v1/reviews/periods` | JWT | review periods |
| POST | `/api/v1/reviews` | JWT + write limit | submit review |
| GET | `/api/v1/diagnostics/lifetimes` | anonymous | DI lifetimes |
| GET | `/api/v1/diagnostics/request` | anonymous | request/response facts |
| GET | `/api/v1/diagnostics/events` | anonymous | polymorphic JSON |
| GET | `/api/v1/diagnostics/json/stream` | anonymous | `Utf8JsonWriter` |
| POST | `/api/v1/diagnostics/json/scan` | anonymous | `Utf8JsonReader` |

## 12. Project layout

```text
BasicApi/
├── Program.cs                       # minimal hosting + pipeline + mappings
├── BasicApi.csproj                  # net10.0, JWT, OpenAPI/Scalar, OrmLite, MySqlConnector
├── appsettings.json                 # defaults + local connection string
├── appsettings.Development.json     # dev JWT key, verbose logs
├── appsettings.Production.json      # JSON console logs
├── BasicApi.http                    # runnable request collection
├── BAL/
│   └── BALCategory.cs               # category rules + OrmLite reads
├── Controllers/
│   ├── CLCategoryController.cs      # layered category CRUD
│   ├── AuthController.cs            # login + me
│   ├── DiagnosticsController.cs     # DI/JSON probes
│   └── HomeController.cs            # conventional route
├── DAL/
│   ├── DALCategory.cs               # category SQL + schema/seed
│   └── DALPortal.cs                 # users/contributions/reviews SQL + seed
├── Filters/
│   ├── ValidationEndpointFilter.cs
│   └── LockedPeriodEndpointFilter.cs
├── Helpers/
│   ├── CategoryHelper.cs            # validate/presave/save/after-save
│   ├── PasswordHash.cs              # demo SHA-256 password check
│   └── Response.cs                  # IsError/Message/Data
├── Middleware/CorrelationIdMiddleware.cs
├── Minimal/PortalEndpoints.cs       # contributions/reviews minimal APIs
├── Models/
│   ├── DTO/                         # request + response shapes
│   │   ├── dtoCategory.cs, dtoContribution.cs, dtoReview.cs, dtoLogin.cs
│   │   └── *Response.cs, AppInfo.cs, RequestInfo.cs, PortalEvents.cs
│   └── POCO/                        # entities + enums
│       ├── Category.cs
│       └── Contribution.cs, Review.cs, ReviewPeriod.cs, PortalUser.cs, enums
├── Services/                        # PortalService, TokenService, probes
└── Settings/                        # JwtOptions + policy/limiter name constants
```

## 13. Demo checklist

See `testing.md` for the full scripted walkthrough. The short version:

1. Start MySQL, run the app, hit `/health`.
2. Get a lead token; list categories; create, duplicate (409), update, delete.
3. Try a jr write (403) and a no-token read (401).
4. Create a contribution; submit invalid input (400); hit the login limiter (429).
5. Submit a locked-period review (409) and a valid one (201).
6. Call `/api/v1/diagnostics/lifetimes` twice; compare ids.
7. Call `/events`, `/json/stream`, `/json/scan`.
8. Confirm `X-Correlation-ID`, structured log line, CORS preflight, OpenAPI and
   the Scalar UI.
9. Walk through `deployment.md` for IIS/Linux/nginx/AOT talking points.

## 14. Viva quick answers

- *Why minimal APIs here?* Contributions/reviews are small resources; the
  endpoint filter pipeline and typed results keep them compact.
- *Why controllers for categories?* The layered CL/BAL/DAL flow with DTO/POCO and
  the Response envelope reads better in a controller action.
- *Why both ORMLite and MySqlConnector?* To show the ORM seam and the explicit
  SQL seam; real code should pick one per concern.
- *What makes the API stateless?* JWT carries identity; categories, users,
  contributions and reviews all live in MySQL, so any instance can serve the
  request.
- *What is the request body on 204?* None. `Results.NoContent()` and
  `NoContent()` enforce that.
