# Demo walkthrough

## Prepare

Run `db/setup-mysql.sql` once as a MySQL administrator, then run the API from
the repository root. `dotnet run` uses the Development launch profile and
listens on port 5025:

```sh
mysql -h 127.0.0.1 -P 3306 -u root -p < db/setup-mysql.sql
dotnet run --project BasicApi/BasicApi.csproj
```

Startup creates tables but inserts no sample rows. Seed them explicitly:

```sh
curl -i -X POST http://localhost:5025/api/v1/demo/seed
```

The seed route is anonymous in Development and returns 404 in other
environments. It creates categories, contributions, reviews and the demo
accounts. Calling it again refreshes demo account passwords and adds missing
sample categories; it does not erase existing business data.

## Demo flow

### 1. Show the host and request pipeline

Open `http://localhost:5025/`, then call `GET /health`. Explain that Kestrel
receives the request, middleware adds a correlation ID and logs the request,
then routing selects the endpoint. Send `X-Correlation-ID: demo-1` and show it
in the response header and application log.

Open `/scalar/v1` to show the API reference. It is available only in
Development.

### 2. Sign in and show authorization

Sign in as the lead account:

```sh
curl -s -X POST http://localhost:5025/api/v1/auth/login \
  -H 'Content-Type: application/json' \
  -d '{"username":"tl","password":"pass123"}'
```

Copy the returned token and call `GET /api/v1/auth/me` with
`Authorization: Bearer <token>`. Then show that a category request without a
token returns 401. A `jr` token can read categories but cannot create one
(403); a `tl` token can create, update and delete a category.

### 3. Show controller CRUD

Use `/api/v1/categories` to list, create, update and delete one temporary
category. The route goes through the category controller, BAL rules and MySQL
DAL. Try a duplicate name for 409 and invalid values for 400. Mention that
`CreatedOn` is preserved on update and the response uses standard HTTP status
codes.

### 4. Show a minimal API workflow

Use `POST /api/v1/contributions` with the lead token. The request includes the
work type, effort and date; the server takes the developer from the JWT and
derives the fiscal quarter from the date. Read the result with
`GET /api/v1/contributions?quarter=Q1%20FY27`, then delete that temporary row.
Send invalid input to see the validation endpoint filter return 400.

For reviews, first call `GET /api/v1/reviews/periods`. Submit a review to the
locked period to get 409, then submit one to the current period for 201. The
reviewer comes from the token. The validation and period filters run before
the endpoint handler.

### 5. Explain rate limiting and CORS

The write policy allows 10 requests per minute per authenticated user; login
allows 5 attempts per minute per client IP. Repeat a login attempt or write
until the API returns 429. Fixed-window responses include the limiter's
`Retry-After` estimate. The sliding-window login policy does not always provide
an exact retry estimate, so its response may omit that header.

CORS matters to browsers, not curl. Show a browser preflight from an allowed
origin and explain that CORS middleware runs before authentication so the
anonymous `OPTIONS` request succeeds. Origins are in
`BasicApi/appsettings.json`.

## Full request collection

`BasicApi/BasicApi.http` contains the runnable routes and example payloads.
Replace `{{token}}` after login and check `GET /api/v1/reviews/periods` before
using a review-period label; periods advance with the UTC date.

## Topics to explain, not benchmark live

- DI registers dependencies that the application actually uses. The database
  connection factory is shared; request workflows are scoped.
- `System.Text.Json` handles the ordinary payloads. Source generation and
  `Utf8JsonReader`/`Utf8JsonWriter` are options for measured startup, AOT,
  streaming or specialized parsing needs; this API does not need those demos.
- `docs/deployment.md` covers publishing to IIS/Linux and when to consider
  trimming, NativeAOT or performance profiling.

Compile with `dotnet build BasicApi/BasicApi.csproj`. Publishing guidance is in
`deployment.md`.
