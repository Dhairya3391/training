# Basic API (.NET Core) — Training TODO

Module focus: the modern minimal-API layer of the portal — request pipeline,
DI, routing, minimal endpoints, JWT, rate limiting, JSON, and logging; published
on IIS or Linux.

Tick boxes **day by day** as you finish. The final item links the module to the
portal project. Hours are from the Training Sheet (WH totals, ~49).

## Day plan (suggested, ~49 WH)

| Days | Focus |
| ------ | ------- |
| 1 | Intro — .NET Core, request/response (2 WH) |
| 2 | Security — CORS, Auth, JWT (3 WH) |
| 3–4 | Foundations — project structure, appsettings, environments (4 WH) |
| 5 | Middleware (5 WH) |
| 6 | Dependency Injection (5 WH) |
| 7 | Routing & Endpoints (3 WH) |
| 8 | Minimal APIs — MapGet/MapPost, binding, validation, filters (4 WH) |
| 9 | Rate Limiting & Endpoint Filters (4 WH) |
| 10 | AOT & Performance (1 WH) + System.Text.Json (2 WH) |
| 11 | Logging (3 WH) + Publish on IIS/Linux (3 WH) |
| 12–13 | TEST — demo (10 WH) |

## Topics

### 1. Introduction (2 WH)

- [x] Introduction to .NET Core
- [ ] How .NET processes request/response

### 2. Security (3 WH)

- [ ] CORS
- [ ] Authentication, Authorization
- [ ] JWT

### 3. Foundations (4 WH + 5 + 5 + 3)

- [ ] Project Structure — Program.cs, minimal hosting model, appsettings.json,
      environments
- [ ] Middleware (5 WH) — pipeline order, built-in, custom middleware
- [ ] Dependency Injection (5 WH) — Transient/Scoped/Singleton, options pattern
- [ ] Routing & Endpoints (3 WH) — conventional vs attribute, route constraints

### 4. Minimal APIs (4 WH)

- [ ] MapGet / MapPost
- [ ] Binding
- [ ] Validation
- [ ] Filters
- [ ] Problem details

### 5. HTTP Features (4 WH)

- [ ] Rate Limiting — built-in policies, fixed/windowed
- [ ] Endpoint Filters — filter pipelines

### 6. Runtime / Perf (1 WH)

- [ ] NativeAOT, trimming, PGO
- [ ] Benchmarks

### 7. JSON (2 WH)

- [ ] System.Text.Json — source generators, polymorphism, Utf8JsonReader/Writer

### 8. Logging & Metrics (3 WH)

- [ ] ILogger, providers
- [ ] Structured logging, correlation IDs

### 9. Publish (3 WH)

- [ ] Publish on IIS or Linux server

### 10. TEST — Demo (10 WH)

- [ ] Complete demo as per definition provided

See `NOTES.md` for the Web API Design Guidelines notes (plural/versioned
routes, status codes, filters) - applies once any of the below gets built.

## Link to project

- [ ] Minimal API for contributions + reviews — `/api/v1/contributions`,
      `/api/v1/reviews` (plural, versioned) (MapGet/MapPost)
- [ ] JWT auth with role claims — authorize per role
- [ ] DI for the data/repository services (Scoped)
- [ ] Custom middleware for logging / correlation ID
- [ ] Rate limiting on review submission
- [ ] Swagger/OpenAPI + problem details
- [ ] Publish the API to IIS/Linux for the integrated product
