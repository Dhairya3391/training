# Appraisal Portal API demo

The local MySQL database is already provisioned and the API has been exercised
against it. You can start with the app and demo flow below. On a fresh machine,
run `mysql -h 127.0.0.1 -P 3306 -u root -p < db/setup-mysql.sql` first.

## Start the app

From the repository root:

```sh
dotnet run --project BasicApi/BasicApi.csproj
```

The Development launch profile uses `http://localhost:5025`. Startup creates
tables if needed but does not add sample rows.

Seed demo data explicitly:

```sh
curl -i -X POST http://localhost:5025/api/v1/demo/seed
```

This route works only in Development. It refreshes the four demo accounts to
the `pass123` password, adds missing sample categories, and adds sample
contributions/reviews when those tables are empty. It does not clear existing
records.

## Demo story

Use this narrative: a lead manages the work categories, an employee logs their
own contribution, and the lead submits a review for the active review period.

### 1. Show the running API

Open `http://localhost:5025/`, `http://localhost:5025/health` and
`http://localhost:5025/scalar/v1`. Explain that the request passes through
middleware before routing chooses a controller or minimal API endpoint.

For the correlation middleware, send an ID and show the response header and
log entry:

```sh
curl -i http://localhost:5025/health -H 'X-Correlation-ID: demo-1'
```

### 2. Sign in as a lead

Capture a lead token in the shell:

```sh
TOKEN=$(curl -sS -X POST http://localhost:5025/api/v1/auth/login \
  -H 'Content-Type: application/json' \
  -d '{"username":"tl","password":"pass123"}' | jq -r .token)
```

Call the current-user endpoint:

```sh
curl http://localhost:5025/api/v1/auth/me -H "Authorization: Bearer $TOKEN"
```

Then call `GET /api/v1/categories` without a token to show 401. Sign in as
`jr` and try to create a category to show 403. A lead token can create and
manage categories.

### 3. Show controller CRUD

Use `BasicApi/BasicApi.http` to list categories, create a temporary category,
update it, and delete it. Try the existing `Testing` name for 409 and invalid
values for 400. Explain the controller -> BAL -> DAL flow and that the data is
stored in MySQL.

### 4. Show contribution creation

With the lead token, submit a contribution:

```sh
curl -i -X POST http://localhost:5025/api/v1/contributions \
  -H "Authorization: Bearer $TOKEN" \
  -H 'Content-Type: application/json' \
  -d '{"type":"Testing","effort":2,"workDate":"2026-06-10","evidenceLink":null}'
```

Point out that the request does not choose the developer: the API uses the
authenticated username. The service derives the fiscal quarter from the work
date. Read the row with `GET /api/v1/contributions?quarter=Q1%20FY27`, then
delete the created row. Send an invalid body to demonstrate the validation
endpoint filter returning 400.

### 5. Show review rules

Call `GET /api/v1/reviews/periods` and use the labels in that response. The
previous period is locked and should return 409; the current period accepts a
review and returns 201. Explain that the reviewer comes from the JWT and the
endpoint filters validate the request and period before the handler writes to
MySQL.

### 6. Explain rate limits and CORS

Repeat login attempts until they return 429 (five attempts per minute per
client IP). Write endpoints allow ten requests per minute per authenticated
user. Fixed-window responses include the retry estimate when the limiter
provides it; the sliding-window login response may omit `Retry-After` rather
than report a guessed time.

CORS applies to browsers. To show a preflight for the configured local origin:

```sh
curl -i -X OPTIONS http://localhost:5025/api/v1/auth/login \
  -H 'Origin: http://localhost:5173' \
  -H 'Access-Control-Request-Method: POST' \
  -H 'Access-Control-Request-Headers: content-type'
```

Explain that CORS runs before authentication so preflight does not need a JWT.

### 7. Wrap up

Use `docs/guide.md` for request flow, DI, routing, JSON and logging. Use
`docs/deployment.md` to discuss IIS/Linux publishing, performance measurement,
trimming and NativeAOT. These are deployment explanations; they are not live
endpoints in this demo.

`BasicApi/BasicApi.http` contains the API requests. Check the current review
period labels from `/api/v1/reviews/periods` rather than relying on old labels.
