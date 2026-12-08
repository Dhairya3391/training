# Notes — Web API design guidelines (13/08)

Guidelines for the API layer, followed by the training demo. The module is built
now; the notes below record both the rules and where the demo implements them.
This is the **.NET Framework 4.8 / ASP.NET Web API 2** module; `api-net-core/` holds
the modern minimal-API module.

## Naming

- Plural nouns for resources: `/contributions`, `/reviews` — not `/contribution`,
  not `/getContributions`.
- No verbs in the route; the HTTP method already says what is happening
  (GET = read, POST = create, PUT = update, DELETE = delete).
- Version in the path (`/api/v1/...`). Web API 2 has no `Asp.Versioning`, so the
  route prefix is literal and `ApiVersionMessageHandler` enforces it.

## Don't change what a method means

- GET never mutates anything.
- DELETE only deletes/deactivates, nothing piggybacking on it.
- 201 returns `Location`; 204 has no body.

## Versioning

- Decide the scheme before the first controller ships. Never release an unversioned
  API — adding a version later breaks existing callers.
- URL-segment versioning is the demo choice; query/header/media-type alternatives
  are documented in `App_Start/WebApiConfig.cs`.
- `api-supported-versions` is added to every response by `ApiVersionMessageHandler`.

## Security

- JWT auth on top of the employee hierarchy (matches `scope.md` — "login on top of
  the hierarchy").
- An unauthenticated request gets 401, never a silent failure. Authenticated but not
  allowed gets 403.
- Role checks use `[Authorize(Roles = "...")]`; the JWT `role` claim is the source.
  `JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear()` keeps that claim name.
- Passwords are salted and hashed (`PasswordHasher`) and compared with a fixed-time
  loop (`CryptographicOperations.FixedTimeEquals` does not exist on net48).

## Validation

- Data annotations on request models (`[Required]`, `[Range(typeof(decimal), "0.5", "24")]`,
  `[Range(1, 5)]`) instead of scattered manual checks.
- Web API 2 does not short-circuit invalid models by itself: `ModelValidationFilter`
  turns `ModelState` errors into the demo's `{ error, message, traceId }` body.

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

- Web API 2 uses filters and OWIN middleware for cross-cutting concerns:
  - `ApiExceptionFilter` → `Filters/ApiExceptionFilter.cs` (`ExceptionFilterAttribute`).
  - `ModelValidationFilter` → `Filters/ModelValidationFilter.cs`.
  - `LoggingFilter` → `Filters/LoggingFilter.cs` (`ActionFilterAttribute`, global).
  - `HttpCacheAttribute` → `Filters/HttpCacheAttribute.cs`.
  - `Trace` / `TraceSource` structured messages, with a `traceId` in error bodies.
- Do not repeat logging/auth/error handling in every action.

## Project link

- Contributions: `/api/v1/contributions` (plural, versioned), CRUD.
- Reviews: `/api/v1/reviews`, submit + list.
- JWT login + `[Authorize]` on protected routes.
- Role-aware access using the seeded `JuniorDeveloper` / `SeniorDeveloper` /
  `TeamLead` / `ProjectLead` roles.
- Web API CORS for the frontend origin (`http://localhost:3000`).
- Swagger 2.0 docs + Swagger UI and a complete Postman asset set.

## Module built (this session)

The training demo lives under `Demo/AppraisalPortal.Api/`:

- **ASP.NET Web API 2 on .NET Framework 4.8**, IIS Express + OWIN/Katana, controllers,
  `HttpConfiguration` — no `net10`, no minimal hosting, no `Program.cs`, no `Global.asax`.
- **Single bootstrap**: `Startup.cs` seeds the DB, wires JWT bearer auth and
  hands off to Web API. Discovered with `[assembly: OwinStartup(...)]`.
- **Auth**: `JwtTokenService` (classic `JwtSecurityTokenHandler`) +
  `UseJwtBearerAuthentication`; built-in `[Authorize(Roles = ...)]`; salted hashing.
- **Cross-cutting**: `ExceptionFilterAttribute`, two `ActionFilterAttribute`s,
  Web API CORS + a versioning `DelegatingHandler`.
- **Caching**: `HttpCacheAttribute` (ETag/304) + `CacheService` over
  `System.Runtime.Caching.MemoryCache`.
- **Controllers**: auth, contributions v1/v2, reviews, demo, docs redirects.
- **Data**: `PortalRepository` over **MySqlConnector** and a real local MySQL
  database (`portal_users`, `portal_contributions`, `portal_reviews`), auto-created
  and seeded on startup. There is no in-memory data fallback.
- **Versioning**: literal `v1`/`v2` route prefixes + `ApiVersionMessageHandler`;
  `[ApiVersion]` kept as metadata for Swagger grouping.
- **Docs**: Swashbuckle 5.x (Swagger 2.0) with per-version documents and Swagger UI.
- **Postman**: v2.1 JSON + schema 3.0 YAML collection, environment, globals,
  runnable Local View flow, specs, CSV/JSON data files and documents under `postman/`.

Decisions to keep when this moves to the real portal API:

- Keep the error body shape `{ error, message, traceId }` for application errors,
  and keep framework 401/404 responses distinct.
- Keep plural + versioned routes; document the version in both the route prefix and
  `[ApiVersion]`.
- Keep the standard status codes (200/201/204/304/400/401/403/404/500).
- Keep the cache seam (`CacheService`) so `MemoryCache` can be swapped for Redis
  without touching controllers.
- Keep one Postman source of truth; if you edit the YAML collection, update the
  portable JSON export (or regenerate both).
