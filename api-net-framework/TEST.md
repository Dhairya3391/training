# TEST — Complete Demo (12 WH)

Complete demo of the Appraisal Portal API with Postman, plus the manual debugging
walkthrough. This module targets **.NET Framework 4.8 / ASP.NET Web API 2**.

## Pre-flight

1. Start local MySQL and create the demo database/user once — see `guide.md`
   §Local database. The API creates and seeds the `portal_*` tables from
   `Startup.Configuration`.
2. Build with `dotnet build api-net-framework/Demo/AppraisalPortal.Api/AppraisalPortal.Api.csproj`
   (works on macOS too — reference assemblies come from NuGet). Expect **0 warnings, 0 errors**.
3. Start the API: open the project in Visual Studio 2022 on Windows and press **F5**
   (IIS Express). `launchSettings.json` pins `http://localhost:52341`. There is no
   `dotnet run`: Web API 2 needs IIS Express or Mono. `Startup.cs` is the single
   bootstrap class (no `Global.asax`).
4. Confirm the server: `http://localhost:52341` (collection variable `baseUrl`).
5. Open Swagger UI: <http://localhost:52341/swagger/ui/index>. Try a protected
   endpoint with the **Authorize** button using a token from login.
6. Redis is optional — the default server cache is `System.Runtime.Caching.MemoryCache`.
   To exercise the Redis provider, run `docker run --rm -d -p 6379:6379 redis` and set
   `Cache:Provider` to `redis` in `Web.config`; otherwise leave it on `memory`.
7. Postman environment: **Appraisal Portal API - Local**.

## Automated run

```bash
postman collection run \
  "api-net-framework/postman/collections/Appraisal Portal API" \
  --environment "api-net-framework/postman/environments/Appraisal Portal - Local.environment.yaml"
```

Expected: **51 requests, 51 test scripts, 113 assertions, 0 failures**.
The JSON export runs too:

```bash
postman collection run \
  api-net-framework/postman/AppraisalPortal.postman_collection.json \
  --environment api-net-framework/postman/AppraisalPortal.postman_environment.json
```

Lint before committing asset changes:

```bash
postman collection lint "api-net-framework/postman/collections/Appraisal Portal API"
```

## Run order (51 requests, 8 folders)

### Auth (01–05)

1. **01 Login – Junior** → 200, saves `token` + `userRole`.
2. **02 Login – Senior** → 200, saves `srToken`.
3. **03 Login – Team Lead** → 200, saves `tlToken`.
4. **04 Login – Project Lead** → 200, saves `plToken`.
5. **05 Login – Wrong Password** → **401** with no token and no ProblemDetails body.

### Security and Errors (06–18)

6. **06 Ping** → 200 (`message: "pong"`).
7. **07 No token** → **401** + `WWW-Authenticate: Bearer`.
8. **08 Invalid token** → **401** + `error="invalid_token"` in the challenge.
9. **09 With token** → 200, JSON, `api-supported-versions`, saves `etag`.
10. **10 Error – Not Found** → **404** `not_found`.
11. **11 Error – Validation** → **400** `validation_failed`.
12. **12 Error – Server** → **500** `server_error`, no stack trace.
13. **13 Unknown Route** → **404** empty body.
14. **14 Demo – Created** → **201** + `Location`.
15. **15 Demo – Deleted** → **204** empty body.
16. **16 Debug Playground** → 200, 3 steps, build mode.
17. **17 Cache first call** → 200, `X-Cache: MISS|HIT`.
18. **18 Cache repeat** → 200, `X-Cache: HIT`.

### Caching, CORS and Versioning (19–28)

19. **19 HTTP Cache – List** → 200, `ETag`, `Cache-Control: max-age=30`, saves `etag`.
20. **20 Conditional GET** → **304**, empty body.
21. **21 Summary first call** → 200, `X-Cache: MISS|HIT`, `X-Cache-Store: memory|redis`.
22. **22 Summary repeat** → 200, `X-Cache: HIT`.
23. **23 CORS allowed preflight** → **200/204** + allow-origin/methods.
24. **24 CORS actual GET** → 200 + allow-origin.
25. **25 CORS disallowed preflight** → **200/204** with no allow-origin.
26. **26 V2 envelope** → 200, `version: "v2"`, page fields.
27. **27 V2 pagination** → 200, `pageSize: 1`.
28. **28 Unsupported V3** → **404**.
28a. **28a Query-string version** → 200, V2 envelope via `?api-version=2.0`.
28b. **28b Header version** → 200, V1 array via `X-Api-Version: 1.0`.

### Contributions (29–39)

29. **29 List** → 200, bare array.
30. **30 Filter developer+quarter** → 200, every row matches.
31. **31 Get by id** → 200.
32. **32 Get unknown id** → **404** `not_found`.
33. **33 Create** → **201**, saves `contributionId`, quarter `Q4`.
34. **34 Create invalid effort** → **400** `validation_failed`.
35. **35 Update as Senior** → 200, effort updated.
36. **36 Update as Junior** → **403**.
37. **37 Delete as Junior** → **403**.
38. **38 Delete as Team Lead** → **204**.
39. **39 Delete as Project Lead** → **204**.

### Files (47–49)

47. **47 Upload evidence** → **201**, 32-hex `id`, `sizeBytes > 0`, saves `fileId`/`fileUrl`.
48. **48 Download** → 200, `Content-Disposition: attachment`, non-empty body.
49. **49 Upload without token** → **401** + `WWW-Authenticate: Bearer`.

Run the collection from the repository root so the multipart `src`
(`api-net-framework/postman/data/sample-evidence.txt`) resolves.

### Reviews (40–42)

40. **40 List** → 200, `data` array, `total` equals row count (MySQL-backed).
41. **41 Create** → **201**, review persisted with a new `id`.
42. **42 Invalid rating** → **400** `validation_failed`.

### Docs (43–45)

43. **43 Swagger v1** → 200, Swagger 2.0, version `v1`, Bearer apiKey scheme.
44. **44 Swagger v2** → 200, version `v2`, no V1 paths.
45. **45 Swagger UI** → 200 HTML (`/swagger` → `/swagger/ui/index`).

### Data Driven (46)

46. **46 Data Driven – Create** → **201**, developer echoes the row.

Optional four-row run:

```bash
postman collection run \
  "api-net-framework/postman/collections/Appraisal Portal API" \
  --environment "api-net-framework/postman/environments/Appraisal Portal - Local.environment.yaml" \
  -d api-net-framework/postman/data/contributions.csv
```

Expected: **4 iterations, 204 requests, 452 assertions, 0 failures**.

## The 12 WH story

1. **Login (1 WH)** — junior token issued; wrong password 401. JWT issue/verify.
2. **Security walk (2 WH)** — anonymous 401, invalid-token 401, authenticated 200,
   error demos 404/400/500, ping 200. AuthN, authZ and exception handling in one pass.
3. **Caching walk (2 WH)** — summary MISS → HIT, `X-Cache`, conditional GET 304.
   HTTP cache + server cache; flip to Redis and show `X-Cache-Store: redis`.
4. **CRUD walk (3 WH)** — create 201, get 200, update 200, delete 403 → 204; upload
   and download an evidence file (201/200, then 401 without a token).
5. **Versioning + tooling (2 WH)** — V2 envelope, unsupported V3, query-string and
   header versioning, CORS preflight, Swagger v1/v2, Swagger UI.
6. **Debugging (1 WH)** — debug playground + breakpoint/conditional/tracepoint/data
   inspector (see `guide.md` §1).
7. **Wrap-up (1 WH)** — confirm all endpoints, collect notes.

## Demo script (talking points while executing)

1. Start the API in Visual Studio; open Swagger UI and Postman side by side.
2. Login → copy token → Swagger **Authorize** (`Bearer {token}`) → call a protected
   endpoint → 200.
3. Postman: no token → 401; with token → 200 + ETag; conditional GET → 304.
4. Create/update/delete with role checks (Junior 403, Team Lead/Project Lead 204).
5. Error demos (404/400/500) — show the `{ error, message, traceId }` body.
6. V2 call — show the envelope difference vs V1; then `/api/v3` → 404.
7. CORS preflight OPTIONS → 200/204 + allow-origin (and the disallowed-origin contrast).
8. Debug playground — run from Postman, then repeat in the IDE with
   breakpoint/conditional/tracepoint.
9. Open `/swagger/docs/v1` and `/swagger/docs/v2`; note the per-version split and the
   Bearer apiKey scheme.

## Manual checks

- [ ] Swagger UI Authorize works with a login token.
- [ ] Breakpoint in `DebugPlayground.Snapshot` hits during request 16.
- [ ] Conditional breakpoint / hit count stops only on the chosen iteration.
- [ ] Tracepoint writes to the Output window without stopping.
- [ ] Data Inspector / Watch shows `Contribution` nicely (`[DebuggerDisplay]`).
- [ ] `dotnet build` is still 0 warnings / 0 errors.
- [ ] File upload/download round trip: request 47 saves `fileId`, request 48 returns the text.
- [ ] Redis provider: `Cache:Provider=redis` + a running Redis, summary shows `X-Cache-Store: redis`.
- [ ] `postman collection lint` reports no issues.
- [ ] Swagger 2.0 specs under `postman/specs/` parse as JSON.

## Hours

- Auth + security: ~3 WH
- CRUD + caching: ~4 WH
- Versioning + Swagger/Swagger UI + Postman setup: ~3 WH
- Debugging + wrap-up: ~2 WH

Total demo time box: **12 WH**.
