# Appraisal Portal API — endpoint guide

Base URL: `http://localhost:52341`
Framework: ASP.NET Core on **.NET 10** (controller-based Web API)
Docs: `/openapi/v1.json`, `/openapi/v2.json`, Scalar at `/scalar/`

## Seeded users

All demo users use password **`pass123`** and live in the MySQL `portal_users`
table (seeded on first startup).

| Username | Display name | Role | Allowed to |
| --- | --- | --- | --- |
| `jr` | Ajay | `JuniorDeveloper` | read, create |
| `sr` | Sara | `SeniorDeveloper` | read, create, update |
| `tl` | Tanvi | `TeamLead` | read, create, update, delete |
| `pl` | Priya | `ProjectLead` | read, create, update, delete |

`AssistantProjectLead` and `Architect` exist in the enum but are not seeded as users.
The create/update/delete role lists still name `Architect`.

## Authentication

`POST /api/v1/auth/login` (anonymous) returns:

```json
{
  "token": "<jwt>",
  "expiresInMinutes": 120,
  "role": "JuniorDeveloper",
  "displayName": "Ajay"
}
```

Send the token as `Authorization: Bearer <jwt>`. JWT details:

- HMAC-SHA256, issuer `AppraisalPortal`, audience `AppraisalPortal.Client`.
- Claims: `sub`, `employeeId`, `displayName`, `role`. `MapInboundClaims = false`,
  so the short claim names survive validation.
- 2-hour expiry, 5-minute clock skew.
- Wrong credentials return **401** with a `application/problem+json` body and no token.
- Missing/invalid token on a protected route returns **401** with
  `WWW-Authenticate: Bearer` (and `error="invalid_token"` for a bad signature).

## Endpoint matrix

### Auth

| Method | Route | Auth | Success | Notes |
| --- | --- | --- | --- | --- |
| POST | `/api/v1/auth/login` | anonymous | 200 | `{ username, password }` → JWT + role. |

### Contributions — V1

| Method | Route | Auth / role | Success | Notes |
| --- | --- | --- | --- | --- |
| GET | `/api/v1/contributions` | any authenticated | 200 | Bare array. Optional `developer`, `quarter` filters. Adds `ETag` + `Cache-Control: public, max-age=30`. |
| GET | `/api/v1/contributions/{id:int}` | any authenticated | 200 | 404 `not_found` when missing. |
| POST | `/api/v1/contributions` | Jr, Sr, TL, PL, Architect | 201 | `Location: /api/v1/contributions/{id}`. Quarter is derived from `workDate`. |
| PUT | `/api/v1/contributions/{id:int}` | Sr, TL, PL, Architect | 200 | Jr → **403**. 404 when missing. |
| DELETE | `/api/v1/contributions/{id:int}` | TL, PL, Architect | 204 | Jr/Sr → **403**. Unknown id still 204. |
| GET | `/api/v1/contributions/summary` | any authenticated | 200 | Cache-aside (`IMemoryCache`, 15 s). `X-Cache: MISS|HIT`, `X-Cache-Store: memory`, `ETag`. |

Create/update payload:

```json
{
  "developer": "ajay",
  "type": "Testing",
  "effort": 3.5,
  "workDate": "2026-11-20",
  "evidenceLink": "https://example.com/evidence/3"
}
```

`type` is one of `Development`, `Testing`, `CodeReview`, `Documentation`,
`Research`, `Other` (serialized as strings).
Validation: `developer` required, `effort` in **0.5–24**, `type` required.
Failures return 400 with the standard error body.

### Contributions — V2

| Method | Route | Auth / role | Success | Notes |
| --- | --- | --- | --- | --- |
| GET | `/api/v2/contributions` | any authenticated | 200 | Page envelope: `{ data, page, pageSize, total, version: "v2" }`. Query `page` (default 1), `pageSize` (default 10). |

V2 only has a read endpoint in this demo. It exists to show a breaking response-shape
change selected by the URL version.

### Reviews

| Method | Route | Auth / role | Success | Notes |
| --- | --- | --- | --- | --- |
| GET | `/api/v1/reviews` | any authenticated | 200 | Reviews from MySQL: `{ "data": [...], "total": n }`. |
| POST | `/api/v1/reviews` | Jr, Sr, TL, PL, Architect | 201 | Inserts a review and returns it with its new `id`. `rating` must be 1–5; `fromUser`, `toUser`, `direction` required. Invalid rating → 400. |

Review payload:

```json
{
  "fromUser": "jr",
  "toUser": "sr",
  "direction": "Peer",
  "rating": 4,
  "comment": "Solid code reviews this quarter.",
  "period": "2026-11-01"
}
```

`direction` is `Upward`, `Downward` or `Peer`.

### Demo endpoints (used by the Postman walkthrough)

| Method | Route | Auth | Success | Purpose |
| --- | --- | --- | --- | --- |
| GET | `/api/v1/demo/ping` | anonymous | 200 | `{ message: "pong", build, time }`. |
| GET | `/api/v1/demo/created` | authenticated | 201 | `Location` header points at `/42`. |
| DELETE | `/api/v1/demo/deleted` | authenticated | 204 | Empty body. |
| GET | `/api/v1/demo/error/not-found` | anonymous | 404 | Throws `NotFoundException`. |
| GET | `/api/v1/demo/error/validation` | anonymous | 400 | Throws `ValidationException`. |
| GET | `/api/v1/demo/error/server` | anonymous | 500 | Throws an unhandled exception; no stack trace leaks. |
| GET | `/api/v1/demo/cors` | anonymous | 200 | Named `DemoCors` policy; allows `http://localhost:3000`. |
| GET | `/api/v1/demo/cache` | anonymous | 200 | Fixed-key cache-aside, 30 s TTL, `X-Cache` headers. |
| GET | `/api/v1/demo/debug` | anonymous | 200 | `{ build, steps, contribution }` for the debugging lesson. |

### Docs / tooling

| Method | Route | Purpose |
| --- | --- | --- |
| GET | `/openapi/v1.json` | OpenAPI 3.1 document for API version 1.0. |
| GET | `/openapi/v2.json` | OpenAPI 3.1 document for API version 2.0. |
| GET | `/scalar/` | Scalar interactive reference (all versions in one dropdown). |
| GET | `/swagger.html` | 302 → `/scalar`. Legacy link kept for old notes. |
| GET | `/swagger/docs/{version}` | 302 → `/openapi/{version}.json`. Legacy link kept. |

## Error contract

Application errors use:

```json
{
  "error": "not_found",
  "message": "Contribution 9999 was not found.",
  "traceId": "00-…-…-00"
}
```

| `error` | Status | Source |
| --- | --- | --- |
| `not_found` | 404 | `NotFoundException` |
| `validation_failed` | 400 | `ValidationException`, model validation, invalid review rating |
| `forbidden` | 403 | `ForbiddenException` (kept for parity; role checks use ASP.NET Core authorization) |
| `server_error` | 500 | Any unhandled exception |

Framework-level responses are different on purpose:

- Unknown route → **404** with an empty body.
- Unsupported version (`/api/v3/contributions`) → **404** (no matching route).
- Wrong login → **401** `application/problem+json` from `Unauthorized()`.
- Auth middleware 401 → empty body plus `WWW-Authenticate`.
- Auth middleware 403 → empty body.

## Versioning

Versioning uses `Asp.Versioning`:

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

Controllers declare the implemented version, and the route uses the constraint
instead of a hard-coded segment:

```csharp
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/contributions")]
```

`ReportApiVersions = true` adds `api-supported-versions` to responses.

Alternative readers (documented in `Program.cs` so the trade-off is visible):

| Style | Reader | Request shape |
| --- | --- | --- |
| URL segment (used) | `UrlSegmentApiVersionReader` | `/api/v2/contributions` |
| Query string | `QueryStringApiVersionReader` | `/api/contributions?api-version=2.0` |
| Header | `HeaderApiVersionReader` | `X-Api-Version: 2.0` |
| Media type | `MediaTypeApiVersionReader` | `Accept: application/json;v=2.0` |
| Combined | `ApiVersionReader.Combine(...)` | any of the above |

## Data store — MySQL

- `PortalRepository` uses **MySqlConnector** and the `AppraisalPortal` connection
  string from `appsettings.json`.
- On startup it creates `portal_users`, `portal_contributions` and `portal_reviews`
  if missing, then seeds four users and two contributions.
- Reads/writes are async (`OpenAsync`, `ExecuteReaderAsync`, `ExecuteNonQueryAsync`);
  the API keeps no in-memory data store.
- The database/user bootstrap is `api-net-framework/Demo/db/setup-mysql.sql`.
- Data is persistent, so repeated collection runs add rows. Drop
  `appraisal_portal_demo` and restart the API for a clean demo.

## Caching

- **HTTP cache**: `[HttpCache(DurationSeconds = 30)]` is an `IAsyncResultFilter`.
  It sets `Cache-Control: public, max-age=30` and a deterministic `ETag` derived from
  the request path + query. A matching `If-None-Match` (quoted or bare) returns
  **304** with no body.
  This is a teaching ETag: it is stable per URL, not a hash of the response body, so
  edits to the data do not change it.
- **Server cache**: `CacheService.GetOrAdd/GetOrAddAsync(key, ttl, factory)` wraps
  `IMemoryCache` (cache-aside). Responses expose `X-Cache: MISS|HIT` and
  `X-Cache-Store: memory`.
  TTLs: 15 s for the summary endpoint, 30 s for `/api/v1/demo/cache`.

## CORS

- Default policy allows origin `http://localhost:3000`, any header, any method.
- Named policy `DemoCors` allows the same origin with `GET` only.
- Allowed preflight → **204** with `Access-Control-Allow-Origin` and
  `Access-Control-Allow-Methods`.
- Disallowed origin preflight → **204** with no allow headers (browser blocks it).
- `POST`/`PUT`/`DELETE` from a browser will trigger a preflight; run the app over
  the same origin or add your frontend origin to the policy.

## OpenAPI and Scalar

`Microsoft.AspNetCore.OpenApi` generates the documents, `Asp.Versioning.OpenApi`
splits them per version, and `Scalar.AspNetCore` renders them. The
`BearerSecuritySchemeTransformer` adds the `Bearer` security scheme to every document
and marks non-`[AllowAnonymous]` operations as requiring it, so Scalar's **Authorize**
button works without hand-editing JSON.

## Running the API

```bash
dotnet build api-net-framework/Demo/AppraisalPortal.Api/AppraisalPortal.Api.csproj
dotnet run --project api-net-framework/Demo/AppraisalPortal.Api
```

The host pins `http://localhost:52341` in `Program.cs` (`UseUrls`). Change that line or
pass `--urls` if the port is taken.
