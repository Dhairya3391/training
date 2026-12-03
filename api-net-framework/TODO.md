# Basic API (.NET 10) — Training TODO

Module focus: the API layer for the portal — debugging, JWT/CORS security,
exception handling, caching, versioning, OpenAPI/Scalar docs, and Postman testing.

Tick boxes **day by day** as you finish. The final section links the module to the
portal project. Hours are from the Training Sheet (WH totals, ~34).

## Day plan (suggested, ~34 WH)

| Days | Focus |
| ------ | ------- |
| 1–2 | Debugging in Visual Studio / VS Code (5 WH) |
| 3 | Security — CORS & Auth (JWT) (5 WH) + Exception Handling (3 WH) |
| 4 | Caching (4 WH) + Versioning |
| 5 | OpenAPI/Scalar (2 WH) + Postman (3 WH) |
| 6 | TEST — complete demo with the Postman collection (12 WH) |

## Topics

### 1. Debugging in Visual Studio / VS Code (5 WH)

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
- [x] Tables auto-created and seeded on startup
- [x] Contributions, users and reviews persisted across restarts

### 2. Security (5 WH + 3 WH)

- [x] CORS — default policy + named `DemoCors` policy
- [x] Authentication — JWT issue and validation
- [x] Authorization — built-in `[Authorize(Roles = "...")]`
- [x] Exception handling — `IExceptionHandler` + `AddProblemDetails`
- [x] Standard error body `{ error, message, traceId }`
- [x] Model validation via `[ApiController]` + data annotations

### 3. Caching (4 WH)

- [x] HTTP caching — `[HttpCache]`, ETag, `If-None-Match` → 304
- [x] Server-side caching — `CacheService` over `IMemoryCache` (no Redis)
- [x] Cache-aside with `X-Cache: HIT|MISS` diagnostics

### 4. Versioning

- [x] Versioning techniques — URL / query / header / media type
- [x] `Asp.Versioning` with `UrlSegmentApiVersionReader`
- [x] `[ApiVersion]` + `api/v{version:apiVersion}` route constraint
- [x] V1 vs V2 breaking response shape
- [x] `api-supported-versions` response header
- [x] Per-version OpenAPI documents

### 5. Tools — OpenAPI and Scalar (2 WH)

- [x] Built-in `Microsoft.AspNetCore.OpenApi` (OpenAPI 3.1)
- [x] `Asp.Versioning.OpenApi` per-version documents
- [x] Bearer security scheme in the documents
- [x] Scalar UI at `/scalar/`
- [x] Legacy `/swagger.html` and `/swagger/docs/{version}` redirects

### 6. Tools — Postman (3 WH)

- [x] v2.1 JSON collection + environment
- [x] Schema 3.0 YAML collection with saved examples
- [x] Environment and globals
- [x] Runnable Local View flow (login → create → update → 403 → delete)
- [x] Static OpenAPI snapshots under `postman/specs/`
- [x] CSV/JSON data files for `-d` iteration runs
- [x] Workspace, API and runbook documents
- [x] Lint-clean collection (`postman collection lint`)

### 7. TEST — Complete Demo (12 WH)

- [x] Demo as per the definition provided
- [x] Automated collection run (46 requests, 0 failures)
- [x] Data-driven run (`-d` CSV / JSON)
- [x] Manual debugger walkthrough
- [x] Presenter runbook

## Link to project

- [x] Contributions API — `/api/v1/contributions` (plural, versioned) —
      POST/GET/PUT/DELETE contributions (developer, type, effort, date, evidence)
- [x] Reviews API — `/api/v1/reviews` submit + list
- [x] JWT auth — login endpoint + `[Authorize]` on protected routes
- [x] Role-aware access (Jr/Sr/TL/PL/Architect)
- [x] CORS enabled for the frontend origin
- [x] OpenAPI/Scalar + Postman assets for all endpoints

## Module status

- Demo app: `Demo/AppraisalPortal.Api/` — **ASP.NET Core, net10.0**, builds clean
  (0 warnings / 0 errors).
- Guide: `guide.md`. Complete demo checklist: `TEST.md`. Design notes: `NOTES.md`.
- Postman: `postman/` — start with `postman/README.md`.
- All changes are uncommitted on the working branch.
