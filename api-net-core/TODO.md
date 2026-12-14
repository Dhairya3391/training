# Basic API (.NET Core) — Training TODO

Module focus: the modern minimal-API layer of the portal — request pipeline,
DI, routing, minimal endpoints, JWT/CORS, rate limiting, JSON, logging,
AOT/performance notes, and publishing on IIS or Linux.

Tick boxes **day by day** as you finish. The final item links the module to the
portal project. Hours are from the Training Sheet (WH totals, ~49).

Demo: `BasicApi/` (net10.0). Category CRUD follows the CL -> BAL -> DAL layered
structure; contributions/reviews use minimal APIs.

## Day plan (suggested, ~49 WH)

| Days | Focus |
| ------ | ------- |
| 1 | Intro — .NET Core, request/response (2 WH) |
| 2 | Security — CORS, Auth, JWT (3 WH) |
| 3–4 | Foundations — project structure, appsettings, environments (4 WH) |
| 5 | Middleware (5 WH) |
| 6 | Dependency Injection (5 WH) |
| 7 | Routing & Endpoints (3 WH) |
| 8 | Minimal APIs — MapGet/MapPost, binding, validation, filters (4 WH) |
| 9 | Rate Limiting & Endpoint Filters (4 WH) |
| 10 | AOT & Performance (1 WH) + System.Text.Json (2 WH) |
| 11 | Logging (3 WH) + Publish on IIS/Linux (3 WH) |
| 12–13 | TEST — demo (10 WH) |

## Topics

### 1. Introduction (2 WH)

- [x] Introduction to .NET Core
- [x] How .NET processes request/response — Kestrel -> middleware -> routing ->
      endpoint/controller -> DI -> MySQL -> JSON response (`docs/guide.md` §1)

### 2. Security (3 WH)

- [x] CORS — named policy, exposed correlation header, preflight before auth
- [x] Authentication, Authorization — JWT bearer, 401 vs 403, role policy
- [x] JWT — `sub`/`displayName`/`role` claims, HMAC-SHA256, 2-hour expiry

### 3. Foundations (4 WH + 5 + 5 + 3)

- [x] Project Structure — `Program.cs`, minimal hosting model,
      `appsettings.json`, environments
- [x] Middleware (5 WH) — pipeline order, built-in middleware, custom
      `CorrelationIdMiddleware`
- [x] Dependency Injection (5 WH) — Transient/Scoped/Singleton probes, options
      pattern with `JwtOptions` + `ValidateOnStart`
- [x] Routing & Endpoints (3 WH) — conventional `HomeController`, attribute
      controllers, minimal routes, `{id:int:min(1)}` constraints

### 4. Minimal APIs (4 WH)

- [x] `MapGet` / `MapPost` / `MapDelete` for contributions and reviews
- [x] Binding — route, query, body, DI, `ClaimsPrincipal`
- [x] Validation — `ValidationEndpointFilter<T>` + data annotations
- [x] Filters — `LockedPeriodEndpointFilter`, filter pipeline order
- [x] Problem details — `Results.Problem` / `Results.ValidationProblem` +
      `AddProblemDetails` trace id

### 5. HTTP Features (4 WH)

- [x] Rate Limiting — fixed window for writes, sliding window for login, 429 +
      `Retry-After`
- [x] Endpoint Filters — validation + period filters on the minimal endpoints

### 6. Runtime / Perf (1 WH)

- [x] NativeAOT, trimming, ReadyToRun, PGO — commands + caveats in
      `docs/deployment.md`
- [x] Benchmarks — BenchmarkDotNet/dotnet-counters notes in `docs/deployment.md`

### 7. JSON (2 WH)

- [x] System.Text.Json source generators — explained in `docs/guide.md` §7.1;
      not used in this demo (reflection-based serialization)
- [x] Polymorphism — `PortalEvent` + `kind` discriminator, `JsonStringEnumConverter`
- [x] Utf8JsonReader/Writer — `/diagnostics/json/scan` and `/json/stream`

### 8. Logging & Metrics (3 WH)

- [x] ILogger, providers — console/debug, JSON formatter in Production
- [x] Structured logging — named properties, one request log line
- [x] Correlation IDs — `X-Correlation-ID`, trace id in logs and ProblemDetails
- [x] Metrics next step — `System.Diagnostics.Metrics` / OpenTelemetry noted

### 9. Publish (3 WH)

- [x] Publish on IIS — Hosting Bundle, No Managed Code, `web.config`,
      environment variables (`docs/deployment.md`)
- [x] Publish on Linux — self-contained publish, systemd unit, nginx reverse
      proxy, health probe

### 10. TEST — Demo (10 WH)

- [x] Complete demo as per the definition — `docs/testing.md` scripted walkthrough
- [x] `BasicApi.http` request collection
- [x] Local MySQL schema/seed plus `db/setup-mysql.sql`

## Layered project structure (category)

- [x] `Controllers/CLCategoryController.cs` — request/response only
- [x] `BAL/BALCategory.cs` — logic + ORMLite point reads
- [x] `DAL/DALCategory.cs` — explicit SQL + MySqlConnector
- [x] `Models/DTO/` — request + response DTOs (dtoCategory,
      dtoContribution, dtoReview, dtoLogin, *Response)
- [x] `Models/POCO/` — entities + enums (Category, Contribution,
      Review, ReviewPeriod, PortalUser)
- [x] `Helpers/CategoryHelper.cs` — ValidateBeforePresave, Presave,
      ValidateBeforeSave, Save, Delete, AfterSave
- [x] `Helpers/Response.cs` — IsError / Message / Data
- [x] `category_audit` AfterSave demonstration

## Link to project

- [x] Category CRUD through CL -> BAL -> DAL, persisted in MySQL
- [x] Users, contributions and reviews persisted in MySQL via `DALPortal`
      (int auto-increment keys, hashed demo passwords)
- [x] Minimal API for contributions + reviews — `/api/v1/contributions`,
      `/api/v1/reviews` (plural, versioned)
- [x] JWT auth with role claims — authorize per role
- [x] DI for the data/repository services (Scoped)
- [x] Custom middleware for logging / correlation ID
- [x] Rate limiting on review submission and contribution writes
- [x] OpenAPI + Scalar UI + problem details
- [x] Publish notes for IIS/Linux for the integrated product
