# Basic API (.NET Framework 4.8) — Guide

Module focus: the API layer for the portal — debugging in Visual Studio, JWT + CORS
security, exception handling, HTTP and server caching, API versioning,
Swagger/Swagger UI, Postman and the complete demo.

The demo app lives in `Demo/AppraisalPortal.Api/` — an **ASP.NET Web API 2** app on
**.NET Framework 4.8**, hosted by **IIS Express**, bootstrapped entirely by an
**OWIN `Startup` class**. There is deliberately no `Global.asax`: `Startup.cs` owns
the whole boot sequence (database seed → JWT middleware → Web API dispatcher).

```text
# Windows + Visual Studio 2022: open the project and press F5 (IIS Express).
# The launch profile pins http://localhost:52341 (see launchSettings.json).

# On macOS/Linux you can compile (reference assemblies are a NuGet package):
dotnet build api-net-framework/Demo/AppraisalPortal.Api/AppraisalPortal.Api.csproj
# Running still needs Windows/IIS Express or Mono — the dotnet CLI cannot host net48.
```

| URL | What |
| --- | --- |
| `http://localhost:52341/api/v1/demo/ping` | health-style probe |
| `http://localhost:52341/swagger` | 302 → `/swagger/ui/index` (Swagger UI) |
| `http://localhost:52341/swagger/ui/index` | interactive Swagger UI |
| `http://localhost:52341/swagger/docs/v1` | Swagger 2.0 document, v1 |
| `http://localhost:52341/swagger/docs/v2` | Swagger 2.0 document, v2 |

Postman assets: `api-net-framework/postman/` (start with `postman/README.md`).

## Local database — MySQL

The API uses a real local **MySQL** database through `MySqlConnector` (no in-memory
fallback). Create the database and least-privilege demo user once:

```bash
mysql -h 127.0.0.1 -P 3306 -u root -p \
  < api-net-framework/Demo/db/setup-mysql.sql
```

The connection string lives in `Demo/AppraisalPortal.Api/Web.config`:

```text
Server=127.0.0.1;Port=3306;Database=appraisal_portal_demo;
User ID=appraisal;Password=Appraisal#2026;SslMode=Preferred
```

`PortalRepository.Initialize()` is called from `Startup.Configuration` and creates
`portal_users`, `portal_contributions` and `portal_reviews` if missing, then seeds the
four demo users (`jr`, `sr`, `tl`, `pl` / `pass123`) and two contributions. Data
survives restarts, so repeated collection runs keep adding rows. To reset the demo:

```bash
mysql -h 127.0.0.1 -P 3306 -u root -p \
  -e "DROP DATABASE appraisal_portal_demo;"
# then rerun setup-mysql.sql and start the API
```

> The checked-in demo password is local-only training config. Use a protected
> `Web.config` transform / environment replacement for anything real.

> Mac note: Visual Studio 2022 is Windows-only. On macOS the code compiles with the
> .NET SDK (`Microsoft.NETFramework.ReferenceAssemblies.net48` supplies the reference
> assemblies) but Web API 2 + IIS Express needs Windows, or Mono for a self-hosted
> equivalent. The C# language version is pinned to 7.3 so Core-only syntax cannot
> creep into this module.

## Topic map

| Training sheet | Code / doc | File |
| ------ | ------- | ---- |
| Debugging | `Debugging/`, `/api/v1/demo/debug` | `Demo/AppraisalPortal.Api/Debugging/DebugPlayground.cs`, `Controllers/DemoController.cs` |
| Security — CORS & Auth | Web API CORS + OWIN JWT | `App_Start/WebApiConfig.cs`, `Startup.cs`, `Security/*` |
| Security — Exception Handling | `ExceptionFilterAttribute` | `Filters/ApiExceptionFilter.cs` |
| Caching — HTTP + server | `HttpCacheAttribute`, `CacheService` | `Filters/HttpCacheAttribute.cs`, `Caching/CacheService.cs` |
| Caching — Redis | `StackExchange.Redis` provider + memory fallback | `Caching/CacheService.cs`, `Web.config` |
| Versioning | dynamic path/query/header + `[ApiVersion]` discovery | `Common/ApiVersion.cs`, `App_Start/WebApiConfig.cs` |
| File uploads | `FilesController` over `App_Data/uploads` | `Controllers/FilesController.cs` |
| Data | `PortalRepository` (MySqlConnector) | `Data/PortalRepository.cs` |
| Tools — Swagger | Swashbuckle 5.x + Swagger UI | `App_Start/SwaggerConfig.cs` |
| Tools — Postman | `postman/` | `api-net-framework/postman/` |
| TEST — complete demo | `TEST.md`, `postman/documents/Test-Runbook.md` | `api-net-framework/TEST.md` |

## 1. Debugging (5 WH)

### 1.1 Introduction

- In Visual Studio with IIS Express: `F5` = start with debugging, `Ctrl+F5` = start
  without. The worker process is `iisexpress.exe`; attach with **Debug > Attach to
  Process** if it is already running.
- In VS Code on Windows: attach to `iisexpress.exe` with the C# debugger.
- Debug toolbar: Continue (F5), Step Over (F10), Step Into (F11), Step Out
  (Shift+F11), Stop (Shift+F5).
- Debug windows: Call Stack, Locals, Autos, Watch, Immediate, Output, Threads, Modules.

### 1.2 Debug points

- F9 adds a breakpoint. F5 hits it. F10 steps over, F11 steps into, F5 continues.
- A breakpoint can have a **condition**, a **hit count**, or both.

### 1.3 Debug windows

- **Call Stack** — who called whom, e.g.
  `DemoController.Debug → DebugPlayground.Snapshot → QuarterHelper.ToQuarter`.
- **Locals** — variables of the current frame.
- **Autos** — compiler-suggested locals around the current statement.
- **Watch** — expressions such as `contribution.Effort`, `Quarter`, `steps.Count`.
- **Immediate** — C# REPL in the debug context (`contribution.Effort * 2`).
- **Output** — `Debug.WriteLine` / `Trace` output.

### 1.4 Edit and continue

Break, change a safe statement (a default value, a string), continue with F5.
Edits that change a method signature or control flow force a rebuild/restart.

### 1.5 Conditional breakpoints and tracepoints

- Right-click a breakpoint → **Conditions** → expression (`Effort > 2.5m`) or
  **Hit Count** (`>= 3`).
- Right-click → **Actions** / tracepoint: log a message to Output without stopping.
- Useful when the loop is small but the data is noisy.

### 1.6 Data inspector

Hover a variable for a Data Tip; pin it to keep it. Visual Studio also has the
**Data Inspector** (`Debug > Windows > Data Inspector`). The `Contribution` class
carries `[DebuggerDisplay("Developer: {Developer} Type: {Type} Effort: {Effort}h")]`,
so a collection of contributions is readable without expanding every node.

### 1.7 Conditional compilation

```csharp
#if DEBUG
    // debug-only diagnostics
#endif
```

`DebugPlayground.BuildMode()` uses the same idea to report `DEBUG` or `RELEASE`.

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

In Web API 2, CORS is an attribute-driven filter:

```csharp
// App_Start/WebApiConfig.cs
config.EnableCors(new EnableCorsAttribute("http://localhost:3000", "*", "*"));

// per-action override (GET-only) on /api/v1/demo/cors
[EnableCors(origins: "http://localhost:3000", headers: "*", methods: "GET")]
```

The Web API CORS message handler answers preflight before the action runs. A
disallowed origin gets a 200/204 with no allow-origin header, so the browser blocks
the call.

### 2.2 Authentication vs authorization

- **AuthN** = who are you? A JWT from `POST /api/v1/auth/login`.
- **AuthZ** = what may you do? `[Authorize]` and
  `[Authorize(Roles = "TeamLead,ProjectLead,Architect")]` read the `role` claim.
- Web API 2 has no custom authorize attribute here: the built-in role authorization
  is enough because `RoleClaimType = "role"` keeps the claim name stable.

### 2.3 JWT

- Header.payload.signature, HMAC-SHA256.
- Claims: `sub`, `employeeId`, `displayName`, `role`; 2-hour expiry.
- Issued by `JwtTokenService` with the **classic** `JwtSecurityTokenHandler` (the
  .NET Framework counterpart of Core's modern `JsonWebTokenHandler`).
- Validated by OWIN/Katana `UseJwtBearerAuthentication` in `Startup.cs`:
  issuer, audience, lifetime, signing key, 5-minute clock skew.
- `JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear()` preserves the raw
  claim names (the Framework equivalent of `MapInboundClaims = false`).
- Flow: login → token → `Authorization: Bearer <token>` → OWIN middleware validates →
  `IPrincipal` → `[Authorize]` passes or returns 401/403.

### 2.4 Exception handling

Never leak stack traces. `ApiExceptionFilter` implements `ExceptionFilterAttribute`
and is registered globally in `WebApiConfig`:

```csharp
config.Filters.Add(new ApiExceptionFilter());
config.IncludeErrorDetailPolicy = IncludeErrorDetailPolicy.Never;
```

`ApiException` subclasses map to status codes:

| Exception | Status | `error` |
| --- | --- | --- |
| `NotFoundException` | 404 | `not_found` |
| `ValidationException` | 400 | `validation_failed` |
| `ForbiddenException` | 403 | `forbidden` |
| anything else | 500 | `server_error` |

Every body is `{ error, message, traceId }`. Model validation is handled by
`ModelValidationFilter`, which short-circuits invalid `ModelState` into the same
shape. Login failures return an empty Web API 401; the JWT middleware returns an
empty 401 with `WWW-Authenticate: Bearer` (`invalid_token` for a bad token).

### 2.5 Demo

- `POST /api/v1/auth/login` → token.
- `GET /api/v1/contributions` → 401 without a token, 200 with one.
- `DELETE /api/v1/contributions/{id}` → 403 as Junior, 204 as Team Lead / Project Lead.
- `GET /api/v1/demo/error/not-found|validation|server` → 404/400/500 with the standard body.

### 2.6 Viva talking points

- *CORS vs authentication?* CORS is a browser policy; JWT is application authN.
- *401 vs 403?* 401 = not authenticated; 403 = authenticated but not allowed.
- *JWT expiry/refresh?* Short-lived token + re-login; this demo does not implement refresh.
- *Why a global exception filter?* One place for status mapping; controllers stay clean.
- *Why clear the inbound claim map?* Otherwise `role` becomes a long WS-Federation URI.

## 3. Caching (4 WH)

### 3.1 HTTP caching (ETag / 304)

`[HttpCache(DurationSeconds = 30)]` is an `ActionFilterAttribute`. It sets:

```text
Cache-Control: public, max-age=30
ETag: "<sha256 of path+query>"
```

A request with a matching `If-None-Match` (quoted or unquoted) returns
**304 Not Modified** with no body. Demo: `GET /api/v1/contributions`.

> Teaching caveat: the ETag is derived from the URL only, not the response body, so
> it demonstrates the protocol without pretending to be a production validator.

### 3.2 Server-side caching (cache-aside)

`CacheService.GetOrAdd(key, ttl, factory)` is the cache-aside seam:

1. Look up the key.
2. Hit → return the cached value with `FromCache = true`.
3. Miss → run the factory, store with an absolute expiration, return `FromCache = false`.

Two stores sit behind it, chosen in `Web.config`:

```xml
<add key="Cache:Provider" value="memory" />   <!-- or redis -->
<add key="Cache:RedisConnection" value="localhost:6379" />
<add key="Cache:InstanceName" value="appraisal:" />
```

Memory uses `System.Runtime.Caching.MemoryCache`. Redis uses `StackExchange.Redis`
with JSON values and a key prefix; if the server is unreachable, the request falls
back to memory instead of failing. Start a local Redis with:

```bash
docker run --rm -d -p 6379:6379 redis
```

The controller exposes `X-Cache: HIT|MISS` and `X-Cache-Store: memory|redis`.

### 3.3 Demo

- `GET /api/v1/contributions/summary` — 15 s TTL; first call MISS, repeat HIT.
- `GET /api/v1/demo/cache` — fixed key `demo:cache:key`, 30 s TTL.
- Switch `Cache:Provider` to `redis`, restart the API, repeat the summary call:
  `X-Cache-Store` becomes `redis`.

### 3.4 Viva talking points

- *ETag/304 flow?* Client stores ETag, sends `If-None-Match`, server answers 304.
- *Cache-aside pattern?* Read cache → miss → load source → store → return.
- *What invalidates?* TTL expiry or an explicit `Remove` (the demo relies on TTL).
- *HTTP cache vs server cache?* Client/proxy vs process memory; different lifetimes.
- *MemoryCache or Redis?* Memory is the zero-setup default; Redis is the same
  `CacheService` seam with a shared store, selected by configuration.

## 4. Versioning

Why: a breaking change must not break existing clients.

| Technique | Request shape | Framework mechanism |
| --- | --- | --- |
| URL segment (used) | `/api/v2/contributions` | literal `v2` in `[RoutePrefix]` + `ApiVersionMessageHandler` |
| Query string | `/api/contributions?api-version=2.0` | read `Request.GetQueryNameValuePairs()` in a handler |
| Header | `X-Api-Version: 2.0` | read `request.Headers` in a handler |
| Media type | `Accept: application/json;v=2.0` | content negotiation / handler |
| Combined | any of the above | check all three in the handler |

`Asp.Versioning` has no .NET Framework package, so this module implements a small
equivalent: `[ApiVersion("1.0")]` is controller metadata, while
`Common/ApiVersion.cs` holds `ApiVersionMessageHandler`. Supported versions are
discovered from the attributes, so adding a controller is enough. The handler accepts:

| Style | Request shape |
| --- | --- |
| URL segment | `/api/v2/contributions` |
| Query string | `/api/contributions?api-version=2.0` |
| Header | `X-Api-Version: 2.0` |

Query and header versions are rewritten to the versioned route before Web API routing,
so every scheme reaches the same controller. Unsupported versions (e.g.
`/api/v3/...` → 404) are rejected, and every response carries
`api-supported-versions`.

`SwaggerConfig.MultipleApiVersions` loops the same discovered list, so the v1/v2
documents stay in step with the code.

Demo:

- V1 `GET /api/v1/contributions` → bare array.
- V2 `GET /api/v2/contributions` → `{ data, page, pageSize, total, version: "v2" }`.
- `GET /api/contributions?api-version=2.0` → the same V2 envelope.
- `GET /api/contributions` + `X-Api-Version: 1.0` → the V1 array.
- `/api/v3/contributions` → 404 (no handler declares version 3).

### 4.1 Viva talking points

- *Which style and why?* URL versioning for public APIs: visible, cache-friendly,
  easy to route and document.
- *Breaking vs non-breaking?* Adding optional fields is non-breaking; changing the
  response shape is breaking.
- *Why not rely on Asp.Versioning here?* It targets ASP.NET Core; the Framework demo
  uses a message handler + literal route prefixes instead.
- *What makes it dynamic?* The supported list and Swagger documents come from
  `[ApiVersion]`, and the version can arrive in the path, query string or header.

## 4b. File uploads — evidence

`FilesController` is the portal's evidence attachment endpoint. It is a normal
authenticated resource, not a separate upload service.

| Method | Route | Auth | Success | Notes |
| --- | --- | --- | --- | --- |
| POST | `/api/v1/files` | JWT | 201 | `multipart/form-data`; field `file`. Allowed `.pdf`, `.png`, `.jpg`, `.jpeg`, `.txt`; max 3 MB. Returns `{ id, fileName, sizeBytes, url }` + `Location`. |
| GET | `/api/v1/files/{id}` | JWT | 200 | Streams the stored file as an attachment. Unknown/invalid id → 404 `not_found`. |

How it works:

- `MultipartFormDataStreamProvider` streams the part into `App_Data/uploads`
  (never into memory).
- The validation runs before the file is moved into place: extension allow-list and
  a 3 MB cap. IIS is also capped at 5 MB in `Web.config`, so a larger request is
  rejected before the action runs.
- The stored name is `<guid>_<safe original name>`; the GUID is the public id, which
  keeps the original filename out of the URL.
- The returned `url` is what a client saves in `Contribution.EvidenceLink`.
- Swagger 2.0 cannot infer a multipart form from `Request.Content`, so
  `FileUploadOperationFilter` adds the `file` field to the UI.

Demo:

1. `POST /api/v1/files` with `api-net-framework/postman/data/sample-evidence.txt` → 201.
2. `GET /api/v1/files/{id}` → 200, `Content-Disposition: attachment`.
3. `POST /api/v1/files` without a token → 401.
4. Upload a `.exe` or a >3 MB file → 400 `validation_failed`.

> Files are local to the server; the demo does not clean them up. Delete
> `Demo/AppraisalPortal.Api/App_Data/uploads/*` when resetting the demo.

### 4b.1 Viva talking points

- *Why `multipart/form-data`?* JSON carries text; a file part needs a multipart body.
- *Why validate the extension?* The browser filename is client-controlled; never
  trust it. The GUID name also prevents path traversal and collisions.
- *Why stream to disk?* A 3 MB upload does not need to sit in managed memory.
- *Why no database row?* The GUID filename is the id for a single-file demo; a real
  portal would store metadata and ownership.

## 5. Tools — Swagger and Swagger UI (2 WH)

- `Swashbuckle` 5.6 generates Swagger **2.0** from Web API 2 controllers and
  attribute routes, with one document per version from
  `SwaggerConfig.MultipleApiVersions`.
- Documents live at `/swagger/docs/v1` and `/swagger/docs/v2`; the resolver filters
  paths by the literal `v1`/`v2` segment in each route template.
- `BearerSecurityOperationFilter` marks non-`[AllowAnonymous]` operations with the
  `Bearer` apiKey scheme, which gives Swagger UI a working **Authorize** button.
- Swagger UI is served at `/swagger/ui/index`; `/swagger` redirects there. The
  version dropdown is enabled through `EnableDiscoveryUrlSelector()`.
- Scalar has no .NET Framework integration; the Core module is where Scalar appears.

## 6. Tools — Postman (3 WH)

- Portable copy: `postman/AppraisalPortal.postman_collection.json` +
  `postman/AppraisalPortal.postman_environment.json`.
- Local View copy: `postman/collections/Appraisal Portal API/` (schema 3.0, one YAML
  file per request, saved examples under `.resources/examples/`).
- 51 requests in 8 folders: Auth; Security and Errors; Caching CORS and Versioning;
  Contributions; Files; Reviews; Docs; Data Driven.
- Small pre-request scripts reset stale tokens, generate a fresh evidence link and
  pass the uploaded `fileId` from the upload request to the download request.
- Flow: **Start → login jr → login sr → login tl → create → update as senior →
  delete as junior (expected 403, `fail` port) → delete as team lead → viewer**.
  See `postman/flows/README.md` for the block wiring.
- Data-driven request 46 runs with `-d postman/data/contributions.csv` or
  `postman/data/contributions.json`. Postman Datasets are a paid feature, so the
  workspace intentionally ships only free iteration files.
- Static Swagger 2.0 snapshots: `postman/specs/appraisal-portal-v1.swagger.json` and
  `appraisal-portal-v2.swagger.json`.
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
| GET | `/api/contributions?api-version=2.0` | JWT | query-string versioning |
| GET | `/api/contributions` + `X-Api-Version: 1.0` | JWT | header versioning |
| POST | `/api/v1/files` | JWT | multipart evidence upload (201) |
| GET | `/api/v1/files/{id}` | JWT | download evidence file |
| GET/POST | `/api/v1/reviews` | JWT / JWT + role | list / submit review |
| GET | `/api/v1/demo/*` | mixed | ping, CORS, cache, debug, errors |
| GET | `/swagger/docs/v1` | - | Swagger 2.0 document (v1) |
| GET | `/swagger/docs/v2` | - | Swagger 2.0 document (v2) |
| GET | `/swagger` | - | 302 → `/swagger/ui/index` |

## Project layout

```text
Demo/AppraisalPortal.Api/
├── Startup.cs                      # single bootstrap: seed → JWT → Web API
├── App_Start/
│   ├── WebApiConfig.cs             # routes, JSON, CORS, filters, versioning
│   └── SwaggerConfig.cs            # Swagger 2.0 docs + UI + Bearer filter
├── Properties/AssemblyInfo.cs      # [assembly: OwinStartup(...)] discovery
├── Web.config                      # connection string, IIS handlers, redirects
├── launchSettings.json             # IIS Express pins http://localhost:52341
├── AppraisalPortal.Api.csproj      # net48, Web API 2 packages, ref assemblies
├── App_Data/uploads/               # evidence files written by FilesController
├── Caching/CacheService.cs         # MemoryCache/Redis cache-aside provider switch
├── Common/                         # ApiError, exceptions, dynamic versioning, quarter helper
├── Controllers/                    # Auth, Contributions V1/V2, Files, Reviews, Demo, Docs
├── Data/PortalRepository.cs        # MySQL tables, seed data, CRUD (MySqlConnector)
├── Debugging/DebugPlayground.cs    # the debugging lesson
├── Filters/                        # exception, validation, HTTP cache, logging
├── Models/                         # entities, request models, enums
└── Security/                       # classic JWT issue, password hashing
```
