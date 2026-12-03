# Basic API (.NET 10) — Guide

Module focus: the API layer for the portal — debugging in Visual Studio / VS Code,
JWT + CORS security, exception handling, HTTP and server caching, API versioning,
OpenAPI/Scalar, Postman and the complete demo.

The demo app lives in `Demo/AppraisalPortal.Api/` — an **ASP.NET Core** app on
**.NET 10** (`Microsoft.NET.Sdk.Web`), built with controllers, dependency injection,
the generic host and the modern middleware pipeline.

```bash
dotnet run --project api-net-framework/Demo/AppraisalPortal.Api
```

| URL | What |
| --- | --- |
| `http://localhost:52341/api/v1/demo/ping` | health-style probe |
| `http://localhost:52341/scalar/` | Scalar API reference |
| `http://localhost:52341/openapi/v1.json` | OpenAPI 3.1 document, v1 |
| `http://localhost:52341/openapi/v2.json` | OpenAPI 3.1 document, v2 |
| `http://localhost:52341/swagger.html` | legacy link → 302 `/scalar` |

Postman assets: `api-net-framework/postman/` (start with `postman/README.md`).

## Local database — MySQL

The API uses a real local **MySQL** database through `MySqlConnector` (no in-memory
fallback). Create the database and least-privilege demo user once:

```bash
mysql -h 127.0.0.1 -P 3306 -u root -p \
  < api-net-framework/Demo/db/setup-mysql.sql
```

The connection string lives in
`Demo/AppraisalPortal.Api/appsettings.json`:

```text
Server=127.0.0.1;Port=3306;Database=appraisal_portal_demo;
User ID=appraisal;Password=Appraisal#2026;SslMode=Preferred
```

On startup `PortalRepository.InitializeAsync` creates `portal_users`,
`portal_contributions` and `portal_reviews` if they are missing, then seeds the four
demo users (`jr`, `sr`, `tl`, `pl` / `pass123`) and two contributions. Data survives
restarts, so repeated collection runs keep adding rows. To reset the demo:

```bash
mysql -h 127.0.0.1 -P 3306 -u root -p \
  -e "DROP DATABASE appraisal_portal_demo;"
# then rerun setup-mysql.sql and start the API
```

> The checked-in demo password is local-only training config. Use user secrets or
> environment variables for anything real.

> Mac note: Visual Studio 2022 is Windows-only. On macOS use VS Code with the C#
> Dev Kit, Rider, or the `dotnet` CLI plus `vsdbg`. The .NET 10 runtime, debugger
> and ASP.NET Core pipeline behave the same; only the IDE chrome differs.

## Topic map

| Training sheet | Code / doc | File |
| ------ | ------- | ---- |
| Debugging | `Debugging/`, `/api/v1/demo/debug` | `Demo/AppraisalPortal.Api/Debugging/DebugPlayground.cs`, `Controllers/DemoController.cs` |
| Security — CORS & Auth | `Security/`, `AuthController`, `/api/v1/demo/cors` | `Demo/AppraisalPortal.Api/Security/*`, `Controllers/*` |
| Security — Exception Handling | `IExceptionHandler` implementation | `Demo/AppraisalPortal.Api/Filters/ApiExceptionHandler.cs` |
| Caching — HTTP + server | `HttpCacheAttribute`, `CacheService` | `Demo/AppraisalPortal.Api/Filters/HttpCacheAttribute.cs`, `Caching/CacheService.cs` |
| Versioning | `Asp.Versioning` + V1/V2 controllers | `Controllers/ContributionsV1Controller.cs`, `ContributionsV2Controller.cs` |
| Data | `PortalRepository` (MySqlConnector) | `Demo/AppraisalPortal.Api/Data/PortalRepository.cs` |
| Tools — OpenAPI/Scalar | `Program.cs`, `OpenApi/BearerSecuritySchemeTransformer.cs` | `Demo/AppraisalPortal.Api/Program.cs` |
| Tools — Postman | `postman/` | `api-net-framework/postman/` |
| TEST — complete demo | `TEST.md`, `postman/documents/Test-Runbook.md` | `api-net-framework/TEST.md` |

## 1. Debugging (5 WH)

### 1.1 Introduction

- `dotnet run` starts the app with a debug-friendly build; `dotnet run -c Release`
  builds optimized code.
- In Visual Studio: `F5` = start with debugging, `Ctrl+F5` = start without.
- In VS Code: **Run and Debug** → `.NET: Launch a local .NET Core Web App` (or
  attach to the running process with `dotnet` + `vsdbg`).
- Debug toolbar: Continue (F5), Step Over (F10), Step Into (F11), Step Out
  (Shift+F11), Stop (Shift+F5).
- Debug windows: Call Stack, Locals, Autos, Watch, Immediate, Breakpoints, Output,
  Threads, Modules, Parallel Stacks.

### 1.2 Debug points

- F9 adds a breakpoint. F5 hits it. F10 steps over, F11 steps into, F5 continues.
- A breakpoint can have a **condition**, a **hit count**, or both.

### 1.3 Debug windows

- **Call Stack** — who called whom, e.g.
  `DemoController.Debug → DebugPlayground.Snapshot → QuarterHelper.ToQuarter`.
- **Locals** — variables of the current frame.
- **Autos** — compiler-suggested locals around the current statement.
- **Watch** — expressions such as `contribution.Effort`, `Quarter`,
  `steps.Count`.
- **Immediate** — C# REPL in the debug context (`contribution.Effort * 2`).
- **Output** — `Debug.WriteLine` / `ILogger` output.

### 1.4 Edit and continue

Break, change a safe statement (a default value, a string), continue with F5.
Edits that change a method signature or control flow force a rebuild/restart.

### 1.5 Conditional breakpoints and tracepoints

- Right-click a breakpoint → **Conditions** → expression (`Effort > 2.5m`) or
  **Hit Count** (`>= 3`).
- Right-click → **Actions** / tracepoint: log a message to Output without stopping.
- Useful when the loop is small but the data is noisy.

### 1.6 Data inspector

Hover a variable for a Data Tip; pin it to keep it. Visual Studio 2022 also has the
**Data Inspector** (magnifier / `Debug > Windows > Data Inspector`). The
`Contribution` class carries
`[DebuggerDisplay("Developer: {Developer} Type: {Type} Effort: {Effort}h")]`, so a
collection of contributions is readable without expanding every node.

### 1.7 Conditional compilation

```csharp
#if DEBUG
    // debug-only diagnostics
#endif
```

`DebugPlayground.BuildMode()` uses the same idea to report `DEBUG` or `RELEASE`.
`[Conditional("DEBUG")]` removes call sites in Release builds.

### 1.8 Demo

`GET /api/v1/demo/debug` returns `{ build, steps, contribution }`.

1. Put a breakpoint in `DebugPlayground.Snapshot`'s loop.
2. Add a conditional breakpoint for the third iteration.
3. Add a tracepoint on the same line.
4. Run request 16 from Postman.
5. Inspect `steps` / `contribution` in Locals, Watch or the Data Inspector.

### 1.9 Viva talking points

- *F10 vs F11?* Step over the call vs step into it.
- *Breakpoint vs tracepoint?* Stop vs log-and-continue.
- *Conditional breakpoint with hit count?* Stop only when the condition/count matches.
- *When does edit-and-continue detach?* When the edit is not debug-safe.
- *Why `[DebuggerDisplay]`?* It makes domain objects readable in every debug window.

## 2. Security — CORS & Auth, and exception handling (8 WH)

### 2.1 CORS

Browsers block cross-origin calls unless the server returns CORS headers. For a
non-simple request the browser sends an `OPTIONS` preflight with
`Access-Control-Request-Method`; the server answers with allow-origin, allow-methods
and allow-headers.

In ASP.NET Core, CORS is middleware:

```csharp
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

app.UseCors();
```

The order matters: `UseCors()` must run before `UseAuthentication()` /
`UseAuthorization()`. Per-action override: `[EnableCors("DemoCors")]` on
`GET /api/v1/demo/cors`. Disallowed origins get a 204 preflight with no allow
headers, so the browser blocks the call.

### 2.2 Authentication vs authorization

- **AuthN** = who are you? A JWT from `POST /api/v1/auth/login`.
- **AuthZ** = what may you do? `[Authorize]` and
  `[Authorize(Roles = "TeamLead,ProjectLead,Architect")]` read the `role` claim.

There is no custom `AuthorizeRoleAttribute` anymore: ASP.NET Core's built-in role
authorization is enough because `TokenValidationParameters.RoleClaimType = "role"`
and `MapInboundClaims = false` keep the claim name stable.

### 2.3 JWT

- Header.payload.signature, HMAC-SHA256.
- Claims: `sub`, `employeeId`, `displayName`, `role`; 2-hour expiry.
- Issued by `JwtTokenService` with the modern `JsonWebTokenHandler` (not the legacy
  `JwtSecurityTokenHandler`).
- Validated by `Microsoft.AspNetCore.Authentication.JwtBearer`:
  issuer, audience, lifetime, signing key, 5-minute clock skew.
- Flow: login → token → `Authorization: Bearer <token>` → middleware validates →
  `HttpContext.User` → `[Authorize]` passes or returns 401/403.

### 2.4 Exception handling

Never leak stack traces. `ApiExceptionHandler` implements `IExceptionHandler` and is
registered with:

```csharp
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddProblemDetails();   // required by UseExceptionHandler
app.UseExceptionHandler();
```

`ApiException` subclasses map to status codes:

| Exception | Status | `error` |
| --- | --- | --- |
| `NotFoundException` | 404 | `not_found` |
| `ValidationException` | 400 | `validation_failed` |
| `ForbiddenException` | 403 | `forbidden` |
| anything else | 500 | `server_error` |

Every body is `{ error, message, traceId }`. Model validation is handled separately
by `InvalidModelStateResponseFactory`, which returns the same shape for `[ApiController]`
short-circuits. Login failures and auth-middleware 401/403 are intentionally
different: `Unauthorized()` returns RFC 9110 `application/problem+json`, and the
JWT middleware returns an empty body with `WWW-Authenticate`.

### 2.5 Demo

- `POST /api/v1/auth/login` → token.
- `GET /api/v1/contributions` → 401 without a token, 200 with one.
- `DELETE /api/v1/contributions/{id}` → 403 as Junior, 204 as Team Lead / Project Lead.
- `GET /api/v1/demo/error/not-found|validation|server` → 404/400/500 with the standard body.

### 2.6 Viva talking points

- *CORS vs authentication?* CORS is a browser policy; JWT is application authN.
- *401 vs 403?* 401 = not authenticated; 403 = authenticated but not allowed.
- *JWT expiry/refresh?* Short-lived token + re-login; this demo does not implement refresh.
- *Why a global exception handler?* One place for status mapping; controllers stay clean.
- *Why `AddProblemDetails()`?* `UseExceptionHandler()` needs a problem-details service.

## 3. Caching (4 WH)

### 3.1 HTTP caching (ETag / 304)

`[HttpCache(DurationSeconds = 30)]` is an `IAsyncResultFilter`. It sets:

```text
Cache-Control: public, max-age=30
ETag: "<sha256 of path+query>"
```

A request with a matching `If-None-Match` (quoted or unquoted) returns
**304 Not Modified** with no body. Demo: `GET /api/v1/contributions`.

> Teaching caveat: the ETag is derived from the URL only, not the response body, so
> it demonstrates the protocol without pretending to be a production validator.

### 3.2 Server-side caching (cache-aside)

`CacheService.GetOrAdd(key, ttl, factory)` wraps `IMemoryCache`:

1. Look up the key.
2. Hit → return the cached value with `FromCache = true`.
3. Miss → run the factory, store with TTL, return `FromCache = false`.

The controller exposes `X-Cache: HIT|MISS` and `X-Cache-Store: memory`.

### 3.3 Demo

- `GET /api/v1/contributions/summary` — 15 s TTL; first call MISS, repeat HIT.
- `GET /api/v1/demo/cache` — fixed key `demo:cache:key`, 30 s TTL.

### 3.4 Viva talking points

- *ETag/304 flow?* Client stores ETag, sends `If-None-Match`, server answers 304.
- *Cache-aside pattern?* Read cache → miss → load source → store → return.
- *What invalidates?* TTL expiry or an explicit `Remove` (the demo relies on TTL).
- *HTTP cache vs server cache?* Client/proxy vs process memory; different lifetimes.
- *Why `IMemoryCache` and not Redis?* The demo stays single-process; the
  `CacheService` seam is where a distributed cache would plug in.

## 4. Versioning

Why: a breaking change must not break existing clients.

| Technique | Request shape | Reader |
| --- | --- | --- |
| URL segment (used) | `/api/v2/contributions` | `UrlSegmentApiVersionReader` |
| Query string | `/api/contributions?api-version=2.0` | `QueryStringApiVersionReader` |
| Header | `X-Api-Version: 2.0` | `HeaderApiVersionReader` |
| Media type | `Accept: application/json;v=2.0` | `MediaTypeApiVersionReader` |
| Combined | any of the above | `ApiVersionReader.Combine(...)` |

Implementation (`Program.cs`):

```csharp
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
    .AddOpenApi(...);
```

Controllers declare `[ApiVersion("1.0")]` / `[ApiVersion("2.0")]`; the route uses
`api/v{version:apiVersion}/...` instead of hard-coding `v1`/`v2`. `ReportApiVersions`
adds `api-supported-versions` to responses.

Demo:

- V1 `GET /api/v1/contributions` → bare array.
- V2 `GET /api/v2/contributions` → `{ data, page, pageSize, total, version: "v2" }`.
- `/api/v3/contributions` → 404 (no controller declares 3.0).

### 4.1 Viva talking points

- *Which style and why?* URL versioning for public APIs: visible, cache-friendly,
  easy to route and document.
- *Breaking vs non-breaking?* Adding optional fields is non-breaking; changing the
  response shape is breaking.
- *Why not hard-code `v1` in the route?* `[ApiVersion]` + the constraint keeps one
  template, and the package handles selection, discovery and per-version documents.

## 5. Tools — OpenAPI and Scalar (2 WH)

- `Microsoft.AspNetCore.OpenApi` generates OpenAPI 3.1 from the controllers and XML
  comments (`GenerateDocumentationFile` is on).
- `Asp.Versioning.OpenApi` + `.WithDocumentPerVersion()` produce one document per
  version: `/openapi/v1.json`, `/openapi/v2.json`.
- `BearerSecuritySchemeTransformer` implements `IOpenApiDocumentTransformer` and
  `IOpenApiOperationTransformer`: it registers the `Bearer` scheme in every document
  and marks non-`[AllowAnonymous]` operations as requiring it.
- `Scalar.AspNetCore` renders the interactive UI at `/scalar/`; the version dropdown
  is built from `app.DescribeApiVersions()`.
- The old `/swagger.html` and `/swagger/docs/{version}` URLs are kept as 302
  redirects so old notes still work. Swashbuckle is not used.

## 6. Tools — Postman (3 WH)

- Portable copy: `postman/AppraisalPortal.postman_collection.json` +
  `postman/AppraisalPortal.postman_environment.json`.
- Local View copy: `postman/collections/Appraisal Portal API/` (schema 3.0, one YAML
  file per request, saved examples under `.resources/examples/`).
- 46 requests in 7 folders: Auth; Security and Errors; Caching CORS and Versioning;
  Contributions; Reviews; Docs; Data Driven.
- Flow: **Start → login jr → login sr → login tl → create → update as senior →
  delete as junior (expected 403, `fail` port) → delete as team lead → viewer**.
  See `postman/flows/README.md` for the block wiring.
- Data-driven request 46 runs with `-d postman/data/contributions.csv` or
  `postman/data/contributions.json`. Postman Datasets are a paid feature, so the
  workspace intentionally ships only free iteration files.
- See `postman/README.md` for commands, and `postman/documents/Test-Runbook.md` for
  the presenter script.

## 7. TEST — complete demo (12 WH)

See `TEST.md` for the checklist and `postman/documents/Test-Runbook.md` for the
request-by-request script.

## Quick endpoint table

| Method | Route | Auth | Purpose |
| ------ | ----- | ---- | ------- |
| POST | `/api/v1/auth/login` | anonymous | issue JWT |
| GET | `/api/v1/contributions` | JWT | list (ETag, filters) |
| GET | `/api/v1/contributions/{id}` | JWT | one |
| POST | `/api/v1/contributions` | JWT + role | create |
| PUT | `/api/v1/contributions/{id}` | JWT + role | update |
| DELETE | `/api/v1/contributions/{id}` | JWT + role | delete (204) |
| GET | `/api/v1/contributions/summary` | JWT | cache-aside, `X-Cache` |
| GET | `/api/v2/contributions` | JWT | versioned page envelope |
| GET/POST | `/api/v1/reviews` | JWT / JWT + role | list / submit review |
| GET | `/api/v1/demo/*` | mixed | ping, CORS, cache, debug, errors |
| GET | `/openapi/v1.json` | - | OpenAPI JSON (v1) |
| GET | `/openapi/v2.json` | - | OpenAPI JSON (v2) |
| GET | `/scalar/` | - | Scalar UI |

## Project layout

```text
Demo/AppraisalPortal.Api/
├── Program.cs                       # host, DI, auth, CORS, versioning, OpenAPI/Scalar
├── AppraisalPortal.Api.csproj       # net10.0, package references
├── Caching/CacheService.cs          # IMemoryCache cache-aside
├── Common/                          # ApiError, exceptions, quarter helper
├── Controllers/                     # Auth, Contributions V1/V2, Reviews, Demo
├── Data/PortalRepository.cs         # MySQL tables, seed data, CRUD (MySqlConnector)
├── Debugging/DebugPlayground.cs     # the debugging lesson
├── Filters/                         # IExceptionHandler, logging, HTTP cache
├── Models/                          # entities, request models, enums
├── OpenApi/                         # Bearer security scheme transformer
└── Security/                        # JWT issue, password hashing
```
