# Notes — Web API design guidelines (13/08)

Guidelines for the API layer, followed by the training demo. The module is built
now; the notes below record both the rules and where the demo implements them.

## Naming

- Plural nouns for resources: `/contributions`, `/reviews` — not `/contribution`,
  not `/getContributions`.
- No verbs in the route; the HTTP method already says what is happening
  (GET = read, POST = create, PUT = update, DELETE = delete).
- Version in the path (`/api/v1/...`), selected by `[ApiVersion]` + the
  `{version:apiVersion}` route constraint, not a hard-coded segment.

## Don't change what a method means

- GET never mutates anything.
- DELETE only deletes/deactivates, nothing piggybacking on it.
- 201 returns `Location`; 204 has no body.

## Versioning

- Decide the scheme before the first controller ships. Never release an unversioned
  API — adding a version later breaks existing callers.
- URL-segment versioning is the demo choice; query/header/media-type readers are
  documented in `Program.cs` as alternatives.
- `ReportApiVersions = true` exposes `api-supported-versions`.

## Security

- JWT auth on top of the employee hierarchy (matches `scope.md` — "login on top of
  the hierarchy").
- An unauthenticated request gets 401, never a silent failure. Authenticated but not
  allowed gets 403.
- Role checks use `[Authorize(Roles = "...")]`; the JWT `role` claim is the source.
- Passwords are salted and hashed (`PasswordHasher`) and compared with
  `CryptographicOperations.FixedTimeEquals`.

## Validation

- Data annotations on request models (`[Required]`, `[Range(0.5, 24)]`,
  `[Range(1, 5)]`) instead of scattered manual checks.
- `[ApiController]` short-circuits invalid models; `InvalidModelStateResponseFactory`
  keeps the demo's error body instead of the default ProblemDetails shape.

## HTTP status codes

| Code | When |
| --- | --- |
| 200 | successful read/update |
| 201 | created (with `Location`) |
| 204 | deleted / no content |
| 304 | conditional GET, ETag unchanged |
| 400 | validation failure |
| 401 | missing/invalid token, wrong login |
| 403 | authenticated but role not allowed |
| 404 | resource or route not found |
| 500 | unhandled exception |

Use the real code, not 200 with an error message in the body.

## Logging and filters

- ASP.NET Core middleware + filters for cross-cutting concerns:
  - `IExceptionHandler` → `Filters/ApiExceptionHandler.cs`.
  - `IAsyncActionFilter` → `Filters/LoggingFilter.cs` (registered globally with
    `AddService<LoggingFilter>`).
  - `IAsyncResultFilter` → `Filters/HttpCacheAttribute.cs`.
- `ILogger<T>` structured logging, with `traceId` in error bodies for correlation.
- Do not repeat logging/auth/error handling in every action.

## Project link

- Contributions: `/api/v1/contributions` (plural, versioned), CRUD.
- Reviews: `/api/v1/reviews`, submit + list.
- JWT login + `[Authorize]` on protected routes.
- Role-aware access using the seeded `JuniorDeveloper` / `SeniorDeveloper` /
  `TeamLead` / `ProjectLead` roles.
- CORS for the frontend origin (`http://localhost:3000`).
- OpenAPI + Scalar and a complete Postman asset set.

## Module built (this session)

The training demo lives under `Demo/AppraisalPortal.Api/`:

- **ASP.NET Core on .NET 10** (`net10.0`, `Microsoft.NET.Sdk.Web`), controllers,
  DI, generic host — no `net48`, no OWIN, no `Global.asax`/`Startup` split.
- **Auth**: `JwtTokenService` (modern `JsonWebTokenHandler`) +
  `Microsoft.AspNetCore.Authentication.JwtBearer`; built-in
  `[Authorize(Roles = ...)]`; salted password hashing.
- **Cross-cutting**: `IExceptionHandler`, `IAsyncActionFilter`, `IAsyncResultFilter`;
  model validation through `[ApiController]`.
- **Caching**: `HttpCacheAttribute` (ETag/304) + `CacheService` over `IMemoryCache`.
- **Controllers**: auth, contributions v1/v2, reviews, demo endpoints.
- **Data**: `PortalRepository` over **MySqlConnector** and a real local MySQL
  database (`portal_users`, `portal_contributions`, `portal_reviews`), auto-created
  and seeded on startup. There is no in-memory data fallback.
- **Versioning**: `Asp.Versioning` (URL segment reader) with `[ApiVersion]` and
  `api/v{version:apiVersion}/...`.
- **Docs**: built-in OpenAPI + `Asp.Versioning.OpenApi` per-version documents +
  Scalar UI; legacy `/swagger.html` redirects. Swashbuckle is gone.
- **Postman**: v2.1 JSON + schema 3.0 YAML collection, environment, globals,
  runnable Local View flow, specs, CSV/JSON data files and documents under `postman/`.

Decisions to keep when this moves to the real portal API:

- Keep the error body shape `{ error, message, traceId }` for application errors,
  and keep framework 401/404 responses distinct.
- Keep plural + versioned routes, declared with `[ApiVersion]` rather than a
  hard-coded `v1` in the route.
- Keep the standard status codes (200/201/204/304/400/401/403/404/500).
- Keep the cache seam (`CacheService`) so `IMemoryCache` can be swapped for Redis
  without touching controllers.
- Keep one Postman source of truth; if you edit the YAML collection, update the
  portable JSON export (or regenerate both).
