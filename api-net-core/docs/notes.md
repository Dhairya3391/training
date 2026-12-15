# API conventions

- Use nouns for resource routes: `/categories`, `/contributions`, `/reviews`.
- Use HTTP methods for actions. Return standard status codes: 201 with a
  location for creation, 204 for deletion, 400 for invalid input, 401/403 for
  authentication/authorization, 404 for missing resources and 409 for
  conflicts.
- Keep HTTP concerns in controllers/endpoints, business rules in services or
  the category BAL, and SQL in the DAL. Bind all SQL values as parameters.
- Request models describe client input; POCOs describe persisted/application
  data. Keep conversion at the service/helper boundary.
- Use DI for dependencies that need configuration, persistence or shared
  application behavior. Choose scoped for request workflows, singleton for
  thread-safe shared factories, and transient only for stateless per-use
  collaborators.
- Validate at the request boundary, then enforce business constraints where
  the relevant data is available. Database constraints remain the final guard
  for uniqueness.
- Use `ILogger<T>` structured properties and correlation IDs so one request
  can be followed through logs. Keep comments for reasons and non-obvious
  constraints; routine code should explain itself through names.
- Keep sample data out of startup. The Development-only seed route inserts it
  explicitly; production data belongs to migrations/imports and operational
  workflows.

The category endpoint retains the existing controller -> BAL -> DAL shape.
Contributions and reviews are focused minimal API examples. See
[`guide.md`](guide.md) for request flow and practical explanations.
