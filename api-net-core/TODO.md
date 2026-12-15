# ASP.NET Core API learning checklist

The runnable examples are in `BasicApi/`; short explanations and the request
flow are in `docs/guide.md`. Use `docs/deployment.md` for publishing topics.

- [x] Request/response flow, minimal hosting, configuration and environments
- [x] CORS, JWT authentication and role authorization
- [x] Middleware order and correlation ID logging middleware
- [x] DI for real dependencies, service lifetimes and validated options
- [x] Controller routing, route constraints and minimal API binding
- [x] Minimal API validation and locked-period endpoint filters
- [x] Fixed-window write and sliding-window login rate limiting
- [x] System.Text.Json defaults and when source generation or UTF-8 APIs help
- [x] Structured logging, correlation IDs and deployment health endpoint
- [x] IIS/Linux deployment, trimming/AOT and performance measurement notes
- [x] MySQL persistence with explicit Development-only sample data seeding
