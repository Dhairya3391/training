# Basic API (.NET Framework) — Training TODO

Module focus: the Web API layer for the portal — debugging, JWT/CORS security,
exception handling, caching, versioning, Swagger docs, and Postman testing.

Tick boxes **day by day** as you finish. The final item links the module to the
portal project. Hours are from the Training Sheet (WH totals, ~34).

## Day plan (suggested, ~34 WH)

| Days | Focus |
| ------ | ------- |
| 1–2 | Debugging in Visual Studio (5 WH) |
| 3 | Security — CORS & Auth (JWT) (5 WH) |
| 4 | Exception Handling (3 WH) |
| 5 | Caching (4 WH) + Versioning |
| 6 | Swagger (2 WH) + Postman (3 WH) |
| 7–8 | TEST — complete demo with Postman collection (12 WH) |

## Topics

### 1. Debugging in Visual Studio (5 WH)

- [ ] Introduction
- [ ] Debug points
- [ ] Different debug windows — Call Stack, Watch
- [ ] Edit and continue
- [ ] Conditional break points
- [ ] Data inspector
- [ ] Conditional compilation

### 2. Security (5 WH + 3 WH)

- [ ] CORS
- [ ] Authentication, Authorization
- [ ] JWT
- [ ] Exception Handling — handling exceptions in APIs

### 3. Caching (4 WH)

- [ ] HTTP caching strategies
- [ ] Redis

### 4. Versioning

- [ ] API versioning techniques

### 5. Tools — Swagger (2 WH)

- [ ] API documentation using Swagger

### 6. Tools — Postman (3 WH)

- [ ] Using Postman for API testing

### 7. TEST — Complete Demo (12 WH)

- [ ] Demo as per definition provided
- [ ] Postman collection

See `NOTES.md` for the Web API Design Guidelines notes (plural/versioned
routes, status codes, filters) - applies once any of the below gets built.

## Link to project

- [ ] Contributions API — `/api/v1/contributions` (plural, versioned) —
      POST/GET contributions (CRUD, developer, type, effort, date,
      evidence link)
- [ ] Reviews API — submit + list reviews (from/to/direction/rating/period)
- [ ] JWT auth — login endpoint + `[Authorize]` on protected routes
- [ ] Role-aware access (Jr/Sr/TL/APL/PL/PA) — authorization logic
- [ ] CORS enabled for the frontend origin
- [ ] Swagger + Postman collection for all endpoints
