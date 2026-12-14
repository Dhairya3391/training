# TEST — Complete Demo (10 WH)

Full walkthrough for the **.NET 10 / ASP.NET Core** module. The app is
`api-net-core/BasicApi/`; the layered category flow is the main project demo,
and contributions/reviews show the minimal API style.

## Pre-flight

1. Start MySQL and create the demo database/user once:

   ```bash
   mysql -h 127.0.0.1 -P 3306 -u root -p < api-net-core/db/setup-mysql.sql
   ```

2. Build with **0 warnings, 0 errors**:

   ```bash
   dotnet build api-net-core/BasicApi/BasicApi.csproj
   ```

3. Run:

   ```bash
   dotnet run --project api-net-core/BasicApi/BasicApi.csproj
   ```

   Expect `Now listening on: http://localhost:5025` and the startup
   `categories`/`category_audit` schema creation. The HTTP profile uses
   `ASPNETCORE_ENVIRONMENT=Development`.

4. Confirm the server:

   ```bash
   curl -i http://localhost:5025/health
   ```

   Expect **200** and `Healthy`.

5. Open `BasicApi/BasicApi.http` in VS Code / Rider / Visual Studio and use the
   same requests, or run the curl sequence below.

Variables used below:

```bash
BASE=http://localhost:5025
```

## 1. Auth and claim flow

### 1.1 Login as team lead

```bash
TOKEN=$(curl -s -X POST $BASE/api/v1/auth/login \
  -H 'Content-Type: application/json' \
  -d '{"username":"tl","password":"pass123"}' | jq -r .token)
echo "$TOKEN" | cut -c1-20
```

Expect **200**, `role: "TeamLead"`, `displayName: "Tanvi"`, and a JWT.
Demo users: `jr`, `sr`, `tl`, `pl` — password `pass123`.

### 1.2 Current user

```bash
curl -s $BASE/api/v1/auth/me -H "Authorization: Bearer $TOKEN"
```

Expect `{"username":"tl","displayName":"Tanvi","role":"TeamLead"}`.

### 1.3 No token -> 401

```bash
curl -i $BASE/api/v1/categories
```

Expect **401** and `WWW-Authenticate: Bearer`.

### 1.4 Junior write -> 403

```bash
JR=$(curl -s -X POST $BASE/api/v1/auth/login \
  -H 'Content-Type: application/json' \
  -d '{"username":"jr","password":"pass123"}' | jq -r .token)

curl -i -X POST $BASE/api/v1/categories \
  -H "Authorization: Bearer $JR" -H 'Content-Type: application/json' \
  -d '{"name":"Junior Try","displayOrder":90}'
```

Expect **403** (authenticated, role not allowed).

## 2. Layered category CRUD (CL -> BAL -> DAL)

### 2.1 List

```bash
curl -s $BASE/api/v1/categories -H "Authorization: Bearer $TOKEN"
```

Expect **200** with the `Response` envelope:

```json
{ "isError": false, "message": "6 categories.", "data": [ ... ] }
```

The seed rows are Development, Testing, CodeReview, Documentation, Research,
Other.

### 2.2 Create -> 201 + Location

```bash
curl -i -X POST $BASE/api/v1/categories \
  -H "Authorization: Bearer $TOKEN" -H 'Content-Type: application/json' \
  -d '{"name":"Demo Category","description":"smoke test","displayOrder":70,"isActive":true}'
```

Expect **201**, `Location: .../api/v1/categories/{id}`, and
`"message":"Category created."`. Save the id:

```bash
ID=7   # replace with the Location id
```

Check MySQL:

```bash
mysql -u appraisal -pAppraisal#2026 appraisal_portal_demo \
  -e "SELECT Id, Name FROM categories WHERE Name='Demo Category';"
mysql -u appraisal -pAppraisal#2026 appraisal_portal_demo \
  -e "SELECT Action, Message FROM category_audit ORDER BY Id DESC LIMIT 1;"
```

The audit row proves `AfterSave` ran.

### 2.3 Duplicate name -> 409

```bash
curl -i -X POST $BASE/api/v1/categories \
  -H "Authorization: Bearer $TOKEN" -H 'Content-Type: application/json' \
  -d '{"name":"Testing","displayOrder":1}'
```

Expect **409** with `"Category name 'Testing' already exists."`.

### 2.4 Validation -> 400 with the same envelope

```bash
curl -i -X POST $BASE/api/v1/categories \
  -H "Authorization: Bearer $TOKEN" -H 'Content-Type: application/json' \
  -d '{"name":"A","displayOrder":1000}'
```

Expect **400**, `isError: true`, `message: "Validation failed."` and field
messages under `data`.

### 2.5 Update -> 200

```bash
curl -i -X PUT $BASE/api/v1/categories/$ID \
  -H "Authorization: Bearer $TOKEN" -H 'Content-Type: application/json' \
  -d '{"name":"Demo Category","description":"updated","displayOrder":75,"isActive":false}'
```

Expect **200** and `"Category updated."`. The row stays in the database with
`IsActive=0`; `GET /categories` hides it and
`GET /categories?includeInactive=true` shows it.

### 2.6 Delete -> 204

```bash
curl -i -X DELETE $BASE/api/v1/categories/$ID \
  -H "Authorization: Bearer $TOKEN"
```

Expect **204** with no body. Repeat the call -> **404**. The delete also writes
a `category_audit` row.

## 3. Minimal APIs (contributions and reviews)

### 3.1 List + filter

```bash
curl -s $BASE/api/v1/contributions -H "Authorization: Bearer $TOKEN"
curl -s "$BASE/api/v1/contributions?developer=ajay&quarter=Q1%20FY27" \
  -H "Authorization: Bearer $TOKEN"
```

Expect **200** and a bare JSON array (no envelope; this is the minimal API
style).

### 3.2 Create -> 201

```bash
curl -i -X POST $BASE/api/v1/contributions \
  -H "Authorization: Bearer $TOKEN" -H 'Content-Type: application/json' \
  -d '{"developer":"ajay","type":"Testing","effort":2.0,"workDate":"2026-06-10"}'
```

Expect **201**, `Location: /api/v1/contributions/{id}`, and the created object
with the quarter auto-assigned (`Q1 FY27`).

### 3.3 Validation filter -> 400

```bash
curl -i -X POST $BASE/api/v1/contributions \
  -H "Authorization: Bearer $TOKEN" -H 'Content-Type: application/json' \
  -d '{"developer":"x","effort":0}'
```

Expect **400** with `errors` for `Developer`, `Type`, `Effort` and `WorkDate`.
This is `ValidationEndpointFilter<dtoContribution>`.

### 3.4 Delete as lead -> 204; as junior -> 403

```bash
curl -i -X DELETE $BASE/api/v1/contributions/3 \
  -H "Authorization: Bearer $TOKEN"
curl -i -X DELETE $BASE/api/v1/contributions/3 \
  -H "Authorization: Bearer $JR"
```

Expect 204 for the lead and 403 for the junior (if the row still exists).

### 3.5 Reviews

```bash
# periods
curl -s $BASE/api/v1/reviews/periods -H "Authorization: Bearer $TOKEN"

# locked period -> 409
curl -i -X POST $BASE/api/v1/reviews \
  -H "Authorization: Bearer $TOKEN" -H 'Content-Type: application/json' \
  -d '{"toUser":"sr","direction":"Upward","rating":4,"period":"Q4 FY26"}'

# unknown period -> 400
curl -i -X POST $BASE/api/v1/reviews \
  -H "Authorization: Bearer $TOKEN" -H 'Content-Type: application/json' \
  -d '{"toUser":"sr","direction":"Upward","rating":4,"period":"Q9 FY99"}'

# valid -> 201, reviewer from the token (tl)
curl -i -X POST $BASE/api/v1/reviews \
  -H "Authorization: Bearer $TOKEN" -H 'Content-Type: application/json' \
  -d '{"toUser":"sr","direction":"Upward","rating":4,"comment":"Nice","period":"Q1 FY27"}'
```

## 4. Rate limiting

### 4.1 Login sliding window -> 429

```bash
for i in $(seq 1 7); do
  curl -s -o /dev/null -w "$i %{http_code}\n" \
    -X POST $BASE/api/v1/auth/login \
    -H 'Content-Type: application/json' \
    -d '{"username":"jr","password":"wrong"}'
done
```

Expect a few 401s then **429** with `Retry-After: 60`.

### 4.2 Write fixed window -> 429

Send 11 `POST /api/v1/contributions` requests in one minute; the 11th gets
**429**. The limiter is `.RequireRateLimiting(RateLimits.Writes)` on the
endpoint.

## 5. Diagnostics: DI, JSON, correlation

### 5.1 DI lifetimes

```bash
curl -s $BASE/api/v1/diagnostics/lifetimes
curl -s $BASE/api/v1/diagnostics/lifetimes
```

The two transient ids differ within a request; `scoped` changes between
requests; `singleton` stays the same.

### 5.2 Request/response facts

```bash
curl -s $BASE/api/v1/diagnostics/request \
  -H 'X-Correlation-ID: demo-42'
```

Expect method, path, header count, the trace id (`demo-42`), authentication
state and environment.

### 5.3 Polymorphic JSON

```bash
curl -s $BASE/api/v1/diagnostics/events
```

Expect two shapes sharing the list with `"kind":"contribution"` and
`"kind":"review"`.

### 5.4 Utf8JsonWriter stream

```bash
curl -s $BASE/api/v1/diagnostics/json/stream
```

Expect `{"environment":"Development","writtenWith":"Utf8JsonWriter","rows":[...]}`.

### 5.5 Utf8JsonReader scan

```bash
curl -s -X POST $BASE/api/v1/diagnostics/json/scan \
  -H 'Content-Type: application/json' \
  -d '{"developer":"ajay","rows":[1,2],"note":"x"}'
```

Expect token/property/array/string counts. Invalid JSON -> **400**.

### 5.6 Correlation ID and structured log

```bash
curl -i $BASE/api/v1/ping -H 'X-Correlation-ID: demo-42'
```

Expect `X-Correlation-ID: demo-42` on the response and a log line in the app
console:

```text
GET /api/v1/ping responded 200 in ... ms
```

with `CorrelationId: demo-42` in the scope.

## 6. CORS, OpenAPI, environment

### 6.1 CORS preflight

```bash
curl -i -X OPTIONS $BASE/api/v1/categories \
  -H 'Origin: http://localhost:5173' \
  -H 'Access-Control-Request-Method: POST' \
  -H 'Access-Control-Request-Headers: authorization,content-type'
```

Expect **204** with `Access-Control-Allow-Origin: http://localhost:5173`.

A different origin gets no allow-origin header.

### 6.2 OpenAPI and Scalar

```bash
curl -s -o /dev/null -w '%{http_code} %{size_download}\n' \
  $BASE/openapi/v1.json

curl -s -o /dev/null -w '%{http_code} %{content_type}\n' \
  $BASE/scalar/v1
```

Expect **200** for the JSON document and **200 text/html** for the Scalar UI.
Both are mapped only in Development. Open `/scalar/v1` in a browser, use the
Authorize button with a token, and call `/api/v1/categories` from the UI.

### 6.3 Environment

```bash
curl -s $BASE/
```

Expect `"environment":"Development"` from `HomeController`.

## 7. Cleanup / reset

Delete the demo category row if the delete step was skipped:

```bash
mysql -u appraisal -pAppraisal#2026 appraisal_portal_demo \
  -e "DELETE FROM categories WHERE Name='Demo Category';"
```

All data persists across restarts. Reset every demo table with:

```bash
mysql -u appraisal -pAppraisal#2026 appraisal_portal_demo \
  -e "DROP TABLE category_audit, categories, users, contributions, reviews;"
```

The app recreates and reseeds them on the next start.

Then restart the API to re-create and seed the tables.

## 8. Not run locally (theoretical)

These are documented in `deployment.md` and are viva topics, not part of the
local smoke test:

- IIS publish with the .NET 10 Hosting Bundle and `AspNetCoreModuleV2`.
- Linux `systemd` unit and nginx reverse proxy.
- Trimming / ReadyToRun / NativeAOT publish commands.
- BenchmarkDotNet project and `dotnet-counters` / `dotnet-trace`.
