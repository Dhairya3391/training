# Notes — Web API Design Guidelines (13/08)

Same guideline doc as `api-net-framework/NOTES.md` (it doesn't distinguish
Framework vs Core), just noting it here too since this module's minimal
APIs will have their own MapGet/MapPost routes to get right.

## Naming

- Plural nouns: `MapGet("/contributions", ...)`, not `/contribution` or
  `/getContributions`. Same rule as the Framework API.
- No verbs in the route, the HTTP method already implies the action.

## Don't change what a method means

- GET stays read-only, DELETE only deletes/deactivates.

## Versioning

- Mandatory before the first minimal API ships, e.g. `/api/v1/reviews`.

## Security

- JWT with role claims (Jr/Sr/TeamLead/etc.) per scope.md's "role decides
  who can see reviews and how they are weighted".
- 401 for unauthenticated, 403 for authenticated-but-not-allowed.

## Validation

- Minimal API has its own binding/validation/filters pipeline (that's on
  the module TODO already) - same idea as data annotations on the Framework
  side, just the newer syntax.

## HTTP status codes

- Same table as the Framework notes: 200/201/400/401/403/404/500/304.
  `Results.Problem()` / problem details for the error cases.

## Logging & filters

- Endpoint filters for the cross-cutting stuff (logging, correlation ID,
  rate limiting) instead of repeating it per endpoint.

## Link to project

Contributions + reviews minimal API endpoints should be `/api/v1/...`
(plural, versioned), JWT-gated with role claims - see `TODO.md`'s "Link to
project" section.
