# Basic API (.NET Framework 4.8) — Training TODO

Module focus: the API layer for the portal — debugging, JWT/CORS security,
exception handling, caching, versioning, Swagger/Swagger UI docs, and Postman testing.

Tick boxes **day by day** as you finish. The final section links the module to the
portal project. Hours are from the Training Sheet (WH totals, ~34).

## Day plan (suggested, ~34 WH)

| Days | Focus |
| ------ | ------- |
| 1–2 | Debugging in Visual Studio / IIS Express (5 WH) |
| 3 | Security — CORS & Auth (JWT) (5 WH) + Exception Handling (3 WH) |
| 4 | Caching (4 WH) + Versioning |
| 5 | Swagger/Swagger UI (2 WH) + Postman (3 WH) |
| 6 | TEST — complete demo with the Postman collection (12 WH) |

## Topics

### 1. Debugging in Visual Studio (5 WH)

- [x] Introduction
- [x] Debug points
- [x] Debug windows — Call Stack, Watch, Locals, Autos, Immediate, Output
- [x] Edit and continue
- [x] Conditional breakpoints and hit counts
- [x] Tracepoints
- [x] Data inspector / `[DebuggerDisplay]`
- [x] Conditional compilation

### 1b. Data — MySQL

- [x] Local database + least-privilege user (`Demo/db/setup-mysql.sql`)
- [x] `PortalRepository` using `MySqlConnector`
- [x] Tables auto-created and seeded from `Startup.Configuration`
- [x] Contributions, users and reviews persisted across restarts

### 2. Security (5 WH + 3 WH)

- [x] CORS — Web API default policy + GET-only `[EnableCors]` override
- [x] Authentication — JWT issue and OWIN validation
- [x] Authorization — built-in `[Authorize(Roles = "...")]`
- [x] Exception handling — `ExceptionFilterAttribute` + `IncludeErrorDetailPolicy.Never`
- [x] Standard error body `{ error, message, traceId }`
- [x] Model validation via `ModelValidationFilter` + data annotations

### 3. Caching (4 WH)

- [x] HTTP caching — `[HttpCache]`, ETag, `If-None-Match` → 304
- [x] Server-side caching — `CacheService` over `System.Runtime.Caching.MemoryCache`
- [x] Redis provider — `StackExchange.Redis` selected by `Cache:Provider=redis`
- [x] Memory fallback when Redis is unreachable
- [x] Cache-aside with `X-Cache: HIT|MISS` and `X-Cache-Store: memory|redis`

### 4. Versioning

- [x] Versioning techniques — URL / query / header / media type
- [x] Dynamic resolution — path, `?api-version=`, or `X-Api-Version`
- [x] Supported versions discovered from `[ApiVersion]`
- [x] Literal `v1`/`v2` prefixes + `ApiVersionMessageHandler`
- [x] `[ApiVersion]` metadata + `api-supported-versions` response header
- [x] V1 vs V2 breaking response shape
- [x] Unsupported V3 → 404
- [x] Per-version Swagger documents

### 5. Tools — Swagger and Swagger UI (2 WH)

- [x] Swashbuckle 5.x (Swagger 2.0)
- [x] `MultipleApiVersions` per-version documents
- [x] Bearer apiKey scheme + operation filter
- [x] Swagger UI at `/swagger/ui/index` (`/swagger` redirects)
- [x] `ApiKey`/doc redirects from the old links

### 6. Tools — Postman (3 WH)

- [x] v2.1 JSON collection + environment
- [x] Schema 3.0 YAML collection with saved examples
- [x] Environment and globals
- [x] Runnable Local View flow (login → create → update → 403 → delete)
- [x] Static Swagger 2.0 snapshots under `postman/specs/`
- [x] CSV/JSON data files for `-d` iteration runs
- [x] Workspace, API and runbook documents
- [x] Pre-request scripts — token reset, fresh evidence link, file id
- [x] Lint-clean collection (`postman collection lint`)

### 7. TEST — Complete Demo (12 WH)

- [x] Demo as per the definition provided
- [x] Automated collection run (51 requests, 0 failures)
- [x] Data-driven run (`-d` CSV / JSON)
- [x] Manual debugger walkthrough
- [x] Presenter runbook

## Link to project

- [x] Contributions API — `/api/v1/contributions` (plural, versioned) —
      POST/GET/PUT/DELETE contributions (developer, type, effort, date, evidence)
- [x] Reviews API — `/api/v1/reviews`, submit + list
- [x] Evidence file upload/download — `/api/v1/files`
- [x] JWT auth — login endpoint + `[Authorize]` on protected routes
- [x] Role-aware access (Jr/Sr/TL/PL/Architect)
- [x] CORS enabled for the frontend origin
- [x] Swagger 2.0 + Swagger UI + Postman assets for all endpoints

## Module status

- Demo app: `Demo/AppraisalPortal.Api/` — **ASP.NET Web API 2, net48**, builds clean
  (0 warnings / 0 errors) with `dotnet build` on macOS via reference assemblies.
  Running the app requires Windows + IIS Express (or Mono).
- Bootstrap: `Startup.cs` is the single entry point — no `Global.asax`,
  no `Program.cs`.
- Guide: `guide.md`. Complete demo checklist: `TEST.md`. Design notes: `NOTES.md`.
- Postman: `postman/` — start with `postman/README.md`.
