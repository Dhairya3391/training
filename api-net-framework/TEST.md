# TEST — Complete Demo (12 WH)

Complete demo of the Appraisal Portal API with Postman, plus the manual debugging
walkthrough.

## Pre-flight

1. Start local MySQL and create the demo database/user (once):
   ```bash
   mysql -h 127.0.0.1 -P 3306 -u root -p \
     < api-net-framework/Demo/db/setup-mysql.sql
   ```
   The API creates and seeds the `portal_*` tables on startup.
2. Build:
   ```bash
   dotnet build api-net-framework/Demo/AppraisalPortal.Api/AppraisalPortal.Api.csproj
   ```
   Expect **0 warnings, 0 errors**.
3. Start the API:
   ```bash
   dotnet run --project api-net-framework/Demo/AppraisalPortal.Api
   ```
4. Confirm the server: `http://localhost:52341` (collection variable `baseUrl`).
5. Open Scalar: <http://localhost:52341/scalar/>. Try a protected endpoint with the
   **Authorize** button using a token from login.
6. Redis is not used — the server cache is the in-process `IMemoryCache`; the data
   store is MySQL.
7. Postman environment: **Appraisal Portal API - Local**.

## Automated run

```bash
postman collection run \
  "api-net-framework/postman/collections/Appraisal Portal API" \
  --environment "api-net-framework/postman/environments/Appraisal Portal - Local.environment.yaml"
```

Expected: **46 requests, 46 test scripts, 98 assertions, 0 failures**.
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

## Run order (46 requests, 7 folders)

### Auth (01–05)

1. **01 Login – Junior** → 200, saves `token` + `userRole`.
2. **02 Login – Senior** → 200, saves `srToken`.
3. **03 Login – Team Lead** → 200, saves `tlToken`.
4. **04 Login – Project Lead** → 200, saves `plToken`.
5. **05 Login – Wrong Password** → **401** `application/problem+json`, no token.

### Security and Errors (06–18)

6. **06 Ping** → 200 (`message: "pong"`).
7. **07 No token** → **401** + `WWW-Authenticate: Bearer`.
8. **08 Invalid token** → **401** + `error="invalid_token"`.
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
21. **21 Summary first call** → 200, `X-Cache: MISS|HIT`, `X-Cache-Store: memory`.
22. **22 Summary repeat** → 200, `X-Cache: HIT`.
23. **23 CORS allowed preflight** → **204** + allow-origin/methods.
24. **24 CORS actual GET** → 200 + allow-origin.
25. **25 CORS disallowed preflight** → **204** with no allow-origin.
26. **26 V2 envelope** → 200, `version: "v2"`, page fields.
27. **27 V2 pagination** → 200, `pageSize: 1`.
28. **28 Unsupported V3** → **404**.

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

### Reviews (40–42)

40. **40 List** → 200, `data` array, `total` equals row count (MySQL-backed).
41. **41 Create** → **201**, review persisted with a new `id`.
42. **42 Invalid rating** → **400** `validation_failed`.

### Docs (43–45)

43. **43 OpenAPI v1** → 200, OpenAPI 3.1, version 1.0, Bearer scheme.
44. **44 OpenAPI v2** → 200, version 2.0, no V1 paths.
45. **45 Scalar UI** → 200 HTML.

### Data Driven (46)

46. **46 Data Driven – Create** → **201**, developer echoes the row.

Optional four-row run:

```bash
postman collection run \
  "api-net-framework/postman/collections/Appraisal Portal API" \
  --environment "api-net-framework/postman/environments/Appraisal Portal - Local.environment.yaml" \
  -d api-net-framework/postman/data/contributions.csv
```

Expected: **4 iterations, 184 requests, 388 assertions, 0 failures**.

## The 12 WH story

1. **Login (1 WH)** — junior token issued; wrong password 401. JWT issue/verify.
2. **Security walk (2 WH)** — anonymous 401, invalid-token 401, authenticated 200,
   error demos 404/400/500, ping 200. AuthN, authZ and exception handling in one pass.
3. **Caching walk (2 WH)** — summary MISS → HIT, `X-Cache`, conditional GET 304.
   HTTP cache + server cache.
4. **CRUD walk (3 WH)** — create 201, get 200, update 200, delete 403 → 204.
5. **Versioning + tooling (2 WH)** — V2 envelope, unsupported V3, CORS preflight,
   OpenAPI v1/v2, Scalar.
6. **Debugging (1 WH)** — debug playground + breakpoint/conditional/tracepoint/data
   inspector (see `guide.md` §1).
7. **Wrap-up (1 WH)** — confirm all endpoints, collect notes.

## Demo script (talking points while executing)

1. Start the API; open Scalar and Postman side by side.
2. Login → copy token → Scalar **Authorize** (`Bearer {token}`) → call a protected
   endpoint → 200.
3. Postman: no token → 401; with token → 200 + ETag; conditional GET → 304.
4. Create/update/delete with role checks (Junior 403, Team Lead/Project Lead 204).
5. Error demos (404/400/500) — show the `{ error, message, traceId }` body.
6. V2 call — show the envelope difference vs V1; then `/api/v3` → 404.
7. CORS preflight OPTIONS → 204 + allow-origin (and the disallowed-origin contrast).
8. Debug playground — run from Postman, then repeat in the IDE with
   breakpoint/conditional/tracepoint.
9. Open `/openapi/v1.json` and `/openapi/v2.json`; note the per-version split and the
   Bearer scheme.

## Manual checks

- [ ] Scalar Authorize works with a login token.
- [ ] Breakpoint in `DebugPlayground.Snapshot` hits during request 16.
- [ ] Conditional breakpoint / hit count stops only on the chosen iteration.
- [ ] Tracepoint writes to the Output window without stopping.
- [ ] Data Inspector / Watch shows `Contribution` nicely (`[DebuggerDisplay]`).
- [ ] `dotnet build` is still 0 warnings / 0 errors.
- [ ] `postman collection lint` reports no issues.
- [ ] `postman spec lint` reports no issues for both OpenAPI snapshots.

## Hours

- Auth + security: ~3 WH
- CRUD + caching: ~4 WH
- Versioning + OpenAPI/Scalar + Postman setup: ~3 WH
- Debugging + wrap-up: ~2 WH

Total demo time box: **12 WH**.
