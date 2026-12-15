# ASP.NET Core API guide

This project is a small appraisal portal backed by MySQL. The API keeps the
existing `Controllers`, `BAL`, `DAL`, `Models`, `Services`, `Filters` and
`Middleware` structure. `Program.cs` is the composition root; each service is
registered only where an endpoint uses it.

## Run it

Create the local database and user using `db/setup-mysql.sql`. The local
connection string is in `appsettings.Development.json`; production must provide
`ConnectionStrings__Portal` through its secret configuration. Then run:

```sh
dotnet run --project BasicApi/BasicApi.csproj
```

Startup creates missing tables only. In Development, seed sample records once:

```http
POST /api/v1/demo/seed
```

The seeded accounts use `pass123`. The seed route returns 404 outside
Development. If demo accounts exist from an earlier version, run the seed
route once to replace their old password hashes. Login at
`POST /api/v1/auth/login`; use the returned JWT as a Bearer token for protected
endpoints.

## Request flow and project structure

```text
Kestrel -> exception/HTTPS/correlation/CORS/auth/rate limit middleware
         -> route -> controller or minimal endpoint -> service/BAL -> DAL -> MySQL
         -> JSON response, back out through middleware -> Kestrel
```

`Program.cs` uses the minimal hosting model: configuration, registrations,
middleware order and route mapping are visible in one place. `appsettings.json`
holds defaults, environment-specific files override them, and environment
variables can override either. Production secrets belong in a secret store or
environment variables.

## Security and HTTP pipeline

- CORS allows only configured browser origins. It runs before authentication
  so browser preflight requests can complete.
- JWT authentication validates issuer, audience, expiry and signature.
  Authorization policies then check roles. Authentication answers who the
  caller is; authorization checks what that caller can do.
- Middleware wraps the whole request. `CorrelationIdMiddleware` sets or accepts
  `X-Correlation-ID`, adds it to the response and logging scope, then calls the
  next component. The response unwinds in reverse order. It makes requests
  traceable across app logs and clients.
- HTTPS redirection and HSTS are enabled outside Development. The local HTTP
  launch profile stays on HTTP so its sample requests work without a local
  HTTPS certificate.
- Endpoint filters run around one minimal endpoint. Validation stops invalid
  request bodies before handler logic; the review-period filter rejects an
  unknown or locked period before creating a review.
- Rate limits protect login attempts and write endpoints. The configured
  fixed-window policy allows 10 writes per minute per authenticated username;
  the segmented sliding window allows 5 login attempts per minute per client
  IP. The fixed-window lease supplies a retry interval; the sliding-window
  policy may not, so its 429 response omits `Retry-After` rather than guessing.
  These in-memory limits apply per app instance; use a distributed limiter when
  multiple instances must share quotas. Behind a proxy, only trusted forwarded
  headers are accepted for the client IP.

## DI and configuration

DI is used for actual dependencies: DALs, services, filters and the shared
database connection factory. DAL/services that hold request-independent
configuration or connection factories are singleton where safe; request
workflow services are scoped. Transient services are useful for cheap,
stateless objects that need a new instance per resolution, but this API has no
such dependency, so there is no artificial lifetime demo.

`JwtOptions` uses the options pattern because JWT settings are a cohesive,
validated configuration section. `ValidateOnStart` fails early if settings
are invalid.

## Routing and API styles

- `HomeController` demonstrates conventional routing for `/`.
- API controllers use attribute routes such as `/api/v1/categories/{id:int}`.
  Constraints reject malformed ids before an action runs.
- `Minimal/PortalEndpoints.cs` shows `MapGet`, `MapPost` and `MapDelete` for
  small resource handlers. Minimal APIs fit focused endpoints where a
  controller class adds little; controllers remain useful for larger CRUD
  resources and shared MVC conventions.
- Minimal API parameters demonstrate route, query, body and DI binding.
  Data annotations validate request DTOs; handlers return HTTP results and
  problem details for errors.

## JSON, logging and performance

`System.Text.Json` serializes ordinary request and response models. Keep the
default serializer for these payload sizes. Source generation is useful when
measured startup, memory or NativeAOT constraints justify maintaining a type
context; this API does not need one. Likewise, use `Utf8JsonReader` or
`Utf8JsonWriter` only for streaming or specialized parsing where profiling
shows regular model binding is insufficient.

ASP.NET Core provides `ILogger<T>` and console logging. The correlation
middleware logs method, path, status and duration as structured fields. Add
metrics or tracing exporters when the deployment environment needs them.

The deployment guide covers IIS/Linux publishing, trimming, NativeAOT and
performance measurement. Optimize only against measurements; this database
application is not an AOT showcase.

## Useful endpoints

| Endpoint | Purpose |
| --- | --- |
| `GET /health` | Hosting health probe |
| `POST /api/v1/auth/login` | Issue a JWT |
| `GET /api/v1/auth/me` | Current authenticated user |
| `/api/v1/categories` | Category CRUD through controller/BAL/DAL |
| `/api/v1/contributions` | Contribution resource via minimal API |
| `/api/v1/reviews` | Review resource via minimal API and endpoint filters |
| `POST /api/v1/demo/seed` | Insert demo rows in Development only |
| `/openapi/v1.json`, `/scalar/v1` | Development API reference |
