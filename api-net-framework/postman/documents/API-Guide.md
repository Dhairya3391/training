# Appraisal Portal API — endpoint guide

Base URL: `http://localhost:52341`
Framework: ASP.NET Web API 2 on **.NET Framework 4.8** (IIS Express + OWIN)
Docs: `/swagger/docs/v1`, `/swagger/docs/v2`, Swagger UI at `/swagger/ui/index`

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
- Claims: `sub`, `employeeId`, `displayName`, `role`. The inbound claim map is cleared
  (`JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear()`), so the short claim
  names survive validation.
- 2-hour expiry, 5-minute clock skew.
- Wrong credentials return an empty **401** with no token.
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
| GET | `/api/v1/contributions/summary` | any authenticated | 200 | Cache-aside (15 s). `X-Cache: MISS|HIT`, `X-Cache-Store: memory|redis`, `ETag`. |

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
change selected by the version.

### Files

| Method | Route | Auth / role | Success | Notes |
| --- | --- | --- | --- | --- |
| POST | `/api/v1/files` | any authenticated | 201 | `multipart/form-data`, field `file`. Allowed `.pdf`, `.png`, `.jpg`, `.jpeg`, `.txt`; max 3 MB. Returns `{ id, fileName, sizeBytes, url }` + `Location`. |
| GET | `/api/v1/files/{id}` | any authenticated | 200 | Streams the stored file as a download. Unknown/invalid id → 404 `not_found`. |

The returned `url` is meant for `Contribution.evidenceLink`. Uploads live under
`Demo/AppraisalPortal.Api/App_Data/uploads`; the GUID in the file name is the id.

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
| GET | `/api/v1/demo/cors` | anonymous | 200 | GET-only `[EnableCors]` override; allows `http://localhost:3000`. |
| GET | `/api/v1/demo/cache` | anonymous | 200 | Fixed-key cache-aside, 30 s TTL, `X-Cache` headers. |
| GET | `/api/v1/demo/debug` | anonymous | 200 | `{ build, steps, contribution }` for the debugging lesson. |

### Docs / tooling

| Method | Route | Purpose |
| --- | --- | --- |
| GET | `/swagger/docs/v1` | Swagger 2.0 document for API version 1.0. |
| GET | `/swagger/docs/v2` | Swagger 2.0 document for API version 2.0. |
| GET | `/swagger` | 302 → `/swagger/ui/index` (Swagger UI). |
| GET | `/swagger/ui/index` | Swagger UI; version dropdown enabled. |
| GET | `/swagger.html` | 302 → `/swagger/ui/index`. Legacy link kept for old notes. |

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
| `forbidden` | 403 | `ForbiddenException` (kept for parity; role checks use Web API `[Authorize]`) |
| `server_error` | 500 | Any unhandled exception |

Framework-level responses are different on purpose:

- Unknown route → **404** with an empty body.
- Unsupported version (`/api/v3/contributions`, `?api-version=3.0`, or
  `X-Api-Version: 3.0`) → **404**.
- Wrong login → **401** with an empty body (`Unauthorized()` in Web API 2).
- OWIN JWT 401 → empty body plus `WWW-Authenticate: Bearer`.
- Web API 403 → empty body.

## Versioning

`Asp.Versioning` has no .NET Framework package, so this module uses a small
equivalent: a literal version segment in each `[RoutePrefix]`, an `[ApiVersion]`
attribute as controller metadata, and a `DelegatingHandler`:

```csharp
// App_Start/WebApiConfig.cs
config.MessageHandlers.Add(new ApiVersionMessageHandler());

// Controller
[ApiVersion("1.0")]
[RoutePrefix("api/v1/contributions")]
```

`ApiVersionMessageHandler` discovers the supported versions from `[ApiVersion]`,
rejects unknown ones, and adds `api-supported-versions` to every response. It accepts:

| Style | Request shape |
| --- | --- |
| URL segment (canonical) | `/api/v2/contributions` |
| Query string | `/api/contributions?api-version=2.0` |
| Header | `/api/contributions` + `X-Api-Version: 2.0` |

Query and header versions are rewritten to the versioned route before Web API
routing. The same discovered list drives the per-version Swagger documents.

## Data store — MySQL

- `PortalRepository` uses **MySqlConnector** and the `AppraisalPortal` connection
  string from `Web.config`.
- On startup it creates `portal_users`, `portal_contributions` and `portal_reviews`
  if missing, then seeds four users and two contributions.
- Reads/writes are async (`OpenAsync`, `ExecuteReaderAsync`, `ExecuteNonQueryAsync`);
  the API keeps no in-memory data store.
- The database/user bootstrap is `api-net-framework/Demo/db/setup-mysql.sql`.
- Data is persistent, so repeated collection runs add rows. Drop
  `appraisal_portal_demo` and restart the API for a clean demo.

## Caching

- **HTTP cache**: `[HttpCache(DurationSeconds = 30)]` is an `ActionFilterAttribute`.
  It sets `Cache-Control: public, max-age=30` and a deterministic `ETag` derived from
  the request path + query. A matching `If-None-Match` (quoted or bare) returns
  **304** with no body.
  This is a teaching ETag: it is stable per URL, not a hash of the response body, so
  edits to the data do not change it.
- **Server cache**: `CacheService.GetOrAdd/GetOrAddAsync(key, ttl, factory)` is the
  cache-aside seam. `Cache:Provider` selects `System.Runtime.Caching.MemoryCache`
  (`memory`, default) or `StackExchange.Redis` (`redis`); Redis values are JSON and
  keyed under `Cache:InstanceName`. If Redis is unreachable, the demo falls back to
  memory. Responses expose `X-Cache: MISS|HIT` and `X-Cache-Store: memory|redis`.
  TTLs: 15 s for the summary endpoint, 30 s for `/api/v1/demo/cache`.

## CORS

- Default policy allows origin `http://localhost:3000`, any header, any method.
- A GET-only `[EnableCors]` override applies to `/api/v1/demo/cors`.
- Allowed preflight → **200/204** with `Access-Control-Allow-Origin` and
  `Access-Control-Allow-Methods`.
- Disallowed origin preflight → **200/204** with no allow headers (browser blocks it).
- `POST`/`PUT`/`DELETE` from a browser will trigger a preflight; run the app over
  the same origin or add your frontend origin to the policy.

## Swagger 2.0 and Swagger UI

Swashbuckle 5.x generates Swagger 2.0 documents from Web API 2 controllers.
`SwaggerConfig.MultipleApiVersions` splits them per version, and the bundled Swagger UI
is served at `/swagger/ui/index`. `BearerSecurityOperationFilter` adds the `Bearer`
apiKey scheme to protected operations, so Swagger UI's **Authorize** button works
without hand-editing JSON.

## Running the API

Open the project in Visual Studio 2022 (Windows) and press **F5** for IIS Express;
`Startup.cs` is the single bootstrap class (no `Global.asax`). The port is pinned to
`http://localhost:52341` in `launchSettings.json` — change
`iisSettings.iisExpress.applicationUrl` if it is taken. The dotnet CLI can build on
any OS but cannot host a .NET Framework web app; see `guide.md` for commands.
