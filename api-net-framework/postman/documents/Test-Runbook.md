# Test runbook — Appraisal Portal smoke demo

A presenter script for the 51-request Postman run. Every request has assertions, so
"pass" means the status, headers and body shape were checked — not just that the call
returned.

## Pre-flight

1. Create the demo database/user and build the project as described in `guide.md`
   (§Local database and the build snippet at the top). Expect **0 warnings,
   0 errors**; the API creates/seeds `portal_users`, `portal_contributions` and
   `portal_reviews` on startup.
2. Start the API: open `Demo/AppraisalPortal.Api` in Visual Studio 2022 (Windows)
   and press **F5** for IIS Express. `launchSettings.json` pins
   `http://localhost:52341`. `Startup.cs` is the single bootstrap class (no
   `Global.asax`); `dotnet run` cannot host a .NET Framework web app.
3. Confirm it is up with `curl -s http://localhost:52341/api/v1/demo/ping` — expect
   `{"message":"pong","build":"DEBUG","time":"…"}`.
4. Open the docs in a browser: <http://localhost:52341/swagger/ui/index>.
5. In Postman, select the **Appraisal Portal API - Local** environment.
6. Optional Redis pass: `docker run --rm -d -p 6379:6379 redis`, set
   `Cache:Provider` to `redis` in `Web.config`, restart the API.

## Run it

```bash
postman collection run \
  "api-net-framework/postman/collections/Appraisal Portal API" \
  --environment "api-net-framework/postman/environments/Appraisal Portal - Local.environment.yaml"
```

Expected summary:

| Metric | Expected |
| --- | --- |
| iterations | 1 |
| requests | 51 |
| test-scripts | 51 |
| prerequest-scripts | 51 |
| assertions | 113 |
| failures | 0 |

> The assertion count can grow when tests are added. The hard requirement is
> **0 failures** and all 51 requests executed. Run from the repository root so the
> multipart upload file resolves.

## Folder-by-folder script

### 1. Auth (01–05)

| # | Request | Expect | What to say |
| --- | --- | --- | --- |
| 01 | Login – Junior | 200, saves `token` | JWT issue; role `JuniorDeveloper`. |
| 02 | Login – Senior | 200, saves `srToken` | Same login, different role. |
| 03 | Login – Team Lead | 200, saves `tlToken` | Delete role. |
| 04 | Login – Project Lead | 200, saves `plToken` | Second delete role. |
| 05 | Login – Wrong Password | 401, `application/problem+json`, no token | AuthN failure is not an application error body. |

### 2. Security and Errors (06–18)

| # | Request | Expect | What to say |
| --- | --- | --- | --- |
| 06 | Ping | 200 | Anonymous health probe. |
| 07 | No token | 401 + `WWW-Authenticate: Bearer` | Middleware rejects before the controller. |
| 08 | Invalid token | 401 + `error="invalid_token"` | Signature is validated, not just presence. |
| 09 | With token | 200, JSON, `api-supported-versions: 1.0, 2.0`, saves `etag` | Authenticated path and version advertisement. |
| 10 | Error – Not Found | 404 `not_found` | `ApiExceptionFilter` maps the exception. |
| 11 | Error – Validation | 400 `validation_failed` | Same error shape. |
| 12 | Error – Server | 500 `server_error` | No stack trace in the body. |
| 13 | Unknown Route | 404, empty body | Framework 404 differs from the app contract. |
| 14 | Created | 201 + `Location` | POST semantics without a real write. |
| 15 | Deleted | 204, empty body | DELETE semantics. |
| 16 | Debug Playground | 200, 3 steps | `DebuggerDisplay` + `Debug.WriteLine` lesson. |
| 17 | Cache first call | 200, `X-Cache: MISS|HIT` | Cold run is MISS; a warm run may be HIT. |
| 18 | Cache repeat | 200, `X-Cache: HIT` | 30 s TTL not expired. |

### 3. Caching, CORS and Versioning (19–28)

| # | Request | Expect | What to say |
| --- | --- | --- | --- |
| 19 | List with ETag | 200, `ETag`, `Cache-Control: max-age=30`, saves `etag` | HTTP cache metadata. |
| 20 | Conditional GET | 304, empty body | Replays `If-None-Match`. |
| 21 | Summary first call | 200, `X-Cache: MISS|HIT`, `X-Cache-Store: memory|redis` | Cache-aside. |
| 22 | Summary repeat | 200, `X-Cache: HIT` | Served from MemoryCache or Redis, whichever is configured. |
| 23 | CORS allowed preflight | 204 + allow-origin/methods | Browser preflight succeeds. |
| 24 | CORS actual GET | 200 + allow-origin | Named policy on the action. |
| 25 | CORS disallowed preflight | 204, no allow-origin | Browser would block it. |
| 26 | V2 envelope | 200, `version: "v2"` + page fields | Breaking response shape. |
| 27 | V2 pagination | 200, `pageSize: 1` | V2-only query parameters. |
| 28 | Unsupported V3 | 404 | No controller declares 3.0. |
| 28a | Query-string version | 200, V2 envelope | `?api-version=2.0` is rewritten to `/api/v2/...`. |
| 28b | Header version | 200, V1 array | `X-Api-Version: 1.0` is rewritten to `/api/v1/...`. |

### 4. Contributions (29–39)

| # | Request | Expect | What to say |
| --- | --- | --- | --- |
| 29 | List | 200, bare array | V1 shape. |
| 30 | Filter `developer=ajay&quarter=Q2` | 200, every row matches | Query filters. |
| 31 | Get id 1 | 200 | Seeded row. |
| 32 | Get id 9999 | 404 `not_found` | Controller-thrown error contract. |
| 33 | Create | 201, saves `contributionId`, quarter `Q4` | Quarter derived from date. |
| 34 | Create invalid effort | 400 `validation_failed` | Data annotations. |
| 35 | Update as Senior | 200, effort 4.0 | Role-gated update. |
| 36 | Update as Junior | 403 | Same endpoint, different role. |
| 37 | Delete as Junior | 403 | Row remains. |
| 38 | Delete as Team Lead | 204 | Allowed role. |
| 39 | Delete as Project Lead | 204 | Idempotent delete. |

### 5. Files (47–49)

| # | Request | Expect | What to say |
| --- | --- | --- | --- |
| 47 | Upload evidence | 201, 32-hex `id`, saves `fileId`/`fileUrl` | Multipart streamed to `App_Data/uploads`; extension + 3 MB checks. |
| 48 | Download | 200, `Content-Disposition: attachment` | The id from 47 streams the file back. |
| 49 | Upload without token | 401 + `WWW-Authenticate: Bearer` | Upload is authenticated like every other write. |

### 6. Reviews (40–42)

| # | Request | Expect | What to say |
| --- | --- | --- | --- |
| 40 | List | 200, `data` array, `total` = row count | Reviews are stored in MySQL and survive restarts. |
| 41 | Create | 201, created review with `id` | Authenticated submit is persisted. |
| 42 | Invalid rating 9 | 400 `validation_failed` | `[Range(1, 5)]`. |

### 7. Docs (43–45)

| # | Request | Expect | What to say |
| --- | --- | --- | --- |
| 43 | Swagger v1 | 200, Swagger 2.0, version `v1`, Bearer apiKey scheme | Swashbuckle 5.x. |
| 44 | Swagger v2 | 200, version `v2`, no V1 paths | One document per version. |
| 45 | Swagger UI | 200 HTML | `/swagger` → `/swagger/ui/index`. |

### 8. Data Driven (46)

| # | Request | Expect | What to say |
| --- | --- | --- | --- |
| 46 | Create from data row | 201, developer echoes the row | Defaults run once in the normal pass; run `-d` for four rows. |

## Optional data-driven run

```bash
postman collection run \
  "api-net-framework/postman/collections/Appraisal Portal API" \
  --environment "api-net-framework/postman/environments/Appraisal Portal - Local.environment.yaml" \
  -d api-net-framework/postman/data/contributions.csv
```

Expected: **4 iterations, 204 requests, 0 failures**. The four CSV rows drive request 46
(`ajay`, `sara`, `tanvi`, `priya`).

## Manual checks the collection cannot do

1. **Swagger Authorize** — open `/swagger/ui/index` (select the v1 document), click Authorize, paste a JWT from request 01,
   call `GET /api/v1/contributions`. Expect 200.
2. **Debugger** — set a breakpoint in `DebugPlayground.Snapshot`, call request 16, step
   through the loop, inspect `Contribution` via `[DebuggerDisplay]`.
3. **Conditional breakpoint** — condition `steps.Count >= 2` or hit count `3`; confirm
   it stops only on the chosen iteration.
4. **Tracepoint** — replace the breakpoint with a tracepoint and watch the Output
   window while the request runs.
5. **CORS in a browser** — from a page served on `http://localhost:3000`, call
   `/api/v1/demo/cors`; then change the origin to confirm the block.
6. **Redis** — set `Cache:Provider=redis`, restart, call `/api/v1/contributions/summary`
   and show `X-Cache-Store: redis`; stop Redis and show the memory fallback.

## Troubleshooting

| Symptom | Fix |
| --- | --- |
| 401 on every request | Run the `Auth` folder first; tokens live in the environment. |
| Cache repeat is MISS | Wait >30 s between requests, or rerun immediately. |
| Update/delete 404 | Another run already deleted `contributionId`; delete the environment override or rerun from the start. |
| Upload says the file cannot be found | Run from the repository root or pass `--working-dir` so `api-net-framework/postman/data/sample-evidence.txt` resolves. |
| Upload returns 400 | The demo accepts `.pdf`, `.png`, `.jpg`, `.jpeg`, `.txt` up to 3 MB. |
| Port 52341 busy | Stop the other process or change `iisSettings.iisExpress.applicationUrl` in `launchSettings.json`. |
