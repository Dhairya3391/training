# Notes — Web API Design Guidelines (13/08)

Nothing built in this module yet, so nothing to fix, but writing this down now
so the guideline doc's rules are actually followed once the controllers exist,
not retrofitted after.

## Naming

- Plural nouns for controllers/resources: `/contributions`, `/reviews`,
  `/employees` - not `/contribution`, not `/getContributions`.
- No verbs in the route - the HTTP method already says what's happening
  (GET = read, POST = create, PUT = update, DELETE = delete).

## Don't change what a method means

- GET never mutates anything, even if it would be convenient.
- DELETE only deletes/deactivates, nothing else piggybacking on it.

## Versioning

- Mandatory, decide the URL scheme before the first controller ships, e.g.
  `/api/v1/contributions`. Never release an unversioned API - going back and
  adding a version later breaks everyone already calling it.

## Security

- JWT auth on top of the employee hierarchy (matches scope.md - "login on
  top of the hierarchy").
- An unauthenticated request gets a 401, never a silent failure.

## Validation

- Data annotations on the request models (contribution effort, review
  rating range, etc.) instead of manual null checks scattered everywhere.

## HTTP status codes

- 200 ok, 201 created, 400 bad request/validation failed, 401 unauthorized,
  403 forbidden, 404 not found, 500 server error. Use the real code, not
  200 with an error message in the body.

## Logging & filters

- log4net or NLog for tracing.
- Action/Authorization/Exception filters for the cross-cutting stuff
  (logging, auth, exception handling) instead of repeating it in every
  controller action.

## Link to project

Once the Contributions/Reviews controllers exist here, they should be
`/api/v1/contributions` and `/api/v1/reviews` (plural, versioned), JWT-gated,
returning the standard status codes above - see `TODO.md`'s "Link to
project" section.
