# Notes — Web API design guidelines (.NET Core)

Same guideline doc as `api-net-framework/NOTES.md` (it doesn't distinguish
Framework vs Core), plus the decisions this module makes. The module is built;
these notes record both the rules and where the demo implements them.

## Naming

- Plural nouns: `/contributions`, `/reviews`, `/categories` — not
  `/getContributions`.
- No verbs in the route; the HTTP method already implies the action. (The
  `/api/v1/ping` probe is the deliberate exception: it is a probe, not a
  resource.)
- Version in the path: `/api/v1/...`. The minimal API group and every
  controller use the same prefix.

## Don't change what a method means

- GET stays read-only, DELETE only deletes/deactivates.
- 201 returns `Location`; 204 has no body.
- POST is create only; PUT is full update by id.

## Layering (CL -> BAL -> DAL)

The category resource follows the requested company structure:

```text
CLCategoryController      request/response, status codes, no SQL
BALCategory               rules, save flow, OrmLite point reads
DALCategory               category SQL, MySqlConnector, schema/seed
DALPortal                 users/contributions/reviews SQL, schema/seed
Models/DTO/               everything crossing the HTTP boundary
                          (dto* requests, *Response outputs, events)
Models/POCO/              entities + enums (Category, Contribution,
                          Review, ReviewPeriod, PortalUser, role/type enums)
Helpers/CategoryHelper    validate/presave/save/delete/after-save
Helpers/Response          IsError / Message / Data
```

Rules of the split:

- Model types are plain classes (DTO and POCO), not records. Constructors keep
  the call sites short; properties are `init`-only so a model cannot be mutated
  after creation.
- Controllers do not open connections, write SQL or validate business rules.
- BAL returns data or a `Response`, never an `ActionResult`.
- DAL queries are parameterised; no string concatenation.
- DTO rules are cheap input rules; POCO rules are save-side rules. Uniqueness
  is a database rule and is checked in BAL before `ValidateBeforeSave`.
- `AfterSave` writes to another table (`category_audit`) only after the main
  write succeeds.

## Save pipeline

```text
ValidateBeforePresave(dto)   data annotations on the request
Presave(dto)                 DTO -> POCO, trim, UTC CreatedOn/ModifiedOn
ValidateBeforeSave(poco)     data annotations on the saved shape
NameExistsAsync(...)         OrmLite unique check -> 409
Save(poco)                   INSERT when Id == 0, otherwise UPDATE
AfterSave(poco, action)      audit row in category_audit
```

Delete uses the same idea: find -> delete -> audit. The order matters: a
failed validation must not reach SQL, and a failed main write must not leave an
audit row.

## ORMLite and MySqlConnector

- OrmLite (ServiceStack.OrmLite.MySqlConnector) is used for point reads and the
  unique-name check in `BALCategory`.
- MySqlConnector is used directly for the list/insert/update/delete/audit SQL in
  `DALCategory`.
- Both are configured from `ConnectionStrings:Portal`.
- OrmLite has its own license terms; the one-table training demo is within the
  free use, but check `servicestack.net/terms` before shipping it commercially.
- This is a teaching split, not a rule: a real codebase should pick one style
  per concern. ORMLite for CRUD and hand-written SQL for reports is a common
  compromise.

## Response envelope

Category endpoints return:

```json
{ "isError": false, "message": "6 categories.", "data": [ ... ] }
```

- `IsError` duplicates the HTTP status for clients that only read the body; the
  status code is still the source of truth.
- `Message` is safe to show to a user.
- `Data` is the POCO/list or a dictionary of validation messages.
- Automatic controller model-state failures are configured to use the same
  envelope, so the shape does not change between manual and framework 400s.
- Minimal API endpoints use `Results.Problem` / `Results.ValidationProblem`
  instead; that keeps the contrast between the two styles visible.

## Security

- JWT with role claims (`jr/sr/tl/pl`) per `project/scope.md`.
- 401 for unauthenticated, 403 for authenticated-but-not-allowed.
- `[Authorize(Policy = Policies.Leads)]` on category writes and contribution
  delete; reads allow any signed-in user.
- `MapInboundClaims = false` + `NameClaimType = "sub"` +
  `RoleClaimType = "role"` keep the claim names stable.
- CORS origins come from `Cors:AllowedOrigins`; the policy runs before auth so
  preflight does not need a token.
- The reviewer on a review comes from the token, never the request body.
- Demo passwords and the dev JWT key are local-only. Production uses env vars.

## Validation

- Data annotations on DTO/request models (`[Required]`, `[StringLength]`,
  `[Range]`).
- Controllers: `[ApiController]` + a custom `InvalidModelStateResponseFactory`
  for the Response envelope.
- Minimal APIs: `ValidationEndpointFilter<T>` -> 400 `ValidationProblem`.
- Business rules (unique name, existing row, locked period) are checked after
  binding, in BAL or an endpoint filter.

## HTTP status codes

| Code | When |
| --- | --- |
| 200 | successful read/update |
| 201 | created (with `Location`) |
| 204 | deleted / no content |
| 400 | validation failure, unknown period/reviewee |
| 401 | missing/invalid token, wrong login |
| 403 | authenticated but role not allowed |
| 404 | resource or route not found |
| 409 | duplicate category name, locked review period |
| 429 | rate limit |
| 500 | unhandled exception (ProblemDetails) |

Use the real code, not 200 with an error message in the body.

## Routing

- Conventional: `{controller=Home}/{action=Index}/{id?}` for `HomeController`.
- Attribute: auth, categories, diagnostics.
- Minimal: contributions, reviews, ping.
- Constraints: `{id:int:min(1)}` rejects non-numeric and non-positive ids
  before the endpoint runs.
- `BasicApi.http` and `guide.md` list every route.

## Middleware order

```text
UseExceptionHandler -> HSTS/HTTPS -> correlation -> CORS -> authN -> authZ
-> rate limiter -> routing/endpoints
```

- Exception handling must be outermost so it sees every failure below it.
- CORS must be before authentication so preflight is anonymous.
- Rate limiting is after auth so 429 is returned to a known caller (and before
  the endpoint so it never does work).
- Custom correlation middleware is the logging seam; it also echoes
  `X-Correlation-ID`.

## Logging

- `ILogger<T>` with named properties, not string concatenation.
- One structured line per request with method/path/status/elapsed.
- Correlation id in the log scope and in the response header.
- ProblemDetails carries the same `traceId`.
- Production uses the JSON console formatter (`appsettings.Production.json`).
- Metrics are not wired yet; `System.Diagnostics.Metrics` + OpenTelemetry is the
  next step, and `dotnet-counters` already reads ASP.NET Core meters.

## System.Text.Json

- `JsonStringEnumConverter` keeps enums readable (`"Testing"`, not `1`).
- Polymorphism uses `[JsonPolymorphic]` + `[JsonDerivedType]` with a `kind`
  discriminator.
- `Utf8JsonWriter` streams JSON without an intermediate graph;
  `Utf8JsonReader` scans the raw body without deserializing.
- Reflection remains enabled for the demo. Full NativeAOT needs typed response
  envelopes and a warning-free publish.

## Rate limiting

- `writes`: fixed window, 10/min, used on POST contributions/reviews.
- `login`: sliding window, 5/min in 5 segments, used on login.
- 429 + `Retry-After: 60`.
- Demo limits are intentionally low so the 429 is easy to demonstrate.

## Shortcuts

- `shortcut: user passwords are stored as unsalted SHA-256 hashes; replace with PBKDF2/Argon2 or ASP.NET Core Identity before real accounts.`
- `shortcut: review periods are configuration in PortalService, not a table; move them to a review_periods table when admins need to open/close windows without a deploy.`
- `shortcut: the JWT signing key has a checked-in Development value; production must read Jwt__Key from the environment.`
- `shortcut: the demo is not fully NativeAOT-clean because Response.Data is object? and MVC/JWT/OpenAPI use reflection; replace with typed results before a real AOT deployment.`
- `shortcut: the category table is created with CREATE TABLE IF NOT EXISTS, not migrations; add a migration tool before the schema changes in production.`

## Link to project

- Categories: `/api/v1/categories` (plural, versioned) through CL/BAL/DAL.
- Contributions: `/api/v1/contributions` (plural, versioned, minimal API).
- Reviews: `/api/v1/reviews` (plural, versioned, minimal API).
- JWT role claims on writes; DI for BAL/DAL; correlation middleware; rate limits;
  OpenAPI + Scalar UI; publish notes in `deployment.md`.
