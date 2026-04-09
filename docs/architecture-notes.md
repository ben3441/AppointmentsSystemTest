# Architecture Notes

Likely interview questions about the implementation, with concise answers.

## 1. Why not use ASP.NET Core Identity?

Identity is designed for applications with user registration, multiple roles, external login providers, two-factor auth, and account management. It scaffolds 7+ tables (`AspNetUsers`, `AspNetRoles`, `AspNetUserClaims`, `AspNetUserLogins`, `AspNetRoleClaims`, `AspNetUserRoles`, `AspNetUserTokens`) and brings significant plumbing.

This application has one admin user and no registration flow. The entire auth requirement is: hash a password, verify it, set a cookie.

The implementation uses:
- `PasswordHasher<T>` — the same PBKDF2-based hasher that Identity uses internally
- `CookieAuthenticationDefaults` — the same cookie middleware Identity configures under the hood
- A 3-column `AdminUsers` table instead of 7+ tables

This is not a third-party or custom crypto solution. It is the framework's own components, composed directly rather than through the Identity abstraction. The trade-off is clear: if the app later needed registration, roles, or external login, Identity would be the right choice. For a single seeded admin, it would be over-engineering.

## 2. How is the password stored and verified?

The seeded admin password (`Admin123!`) is hashed at startup using `PasswordHasher<AdminUser>`, which uses PBKDF2 with HMAC-SHA512, a 128-bit salt, and 210,000 iterations (as of ASP.NET Core 9 defaults). The hash is stored in the `AdminUsers.PasswordHash` column.

On login, `AuthService.ValidateCredentialsAsync` loads the user by email, then calls `PasswordHasher.VerifyHashedPassword()` which extracts the salt and iteration count from the stored hash and re-derives for comparison. It also handles automatic rehashing if the stored hash was created with older/weaker parameters.

At no point is the plain-text password stored or logged.

## 3. Why is the service layer separate from the controllers?

The spec evaluates "maintainability" and "reasonable separation between UI, business logic, and data access." Putting all logic in controllers would make them harder to test, harder to read, and tightly coupled to HTTP concerns.

The service layer (`AppointmentService`, `AuthService`) owns business logic and data access. Controllers handle HTTP: they validate input, map ViewModels to entities, call the service, and choose what to return.

This means:
- Services are testable without HTTP context (the 10 unit tests prove this)
- Controllers stay thin — most are under 15 lines per action
- If the same logic were needed in an API controller later, the service could be reused without duplication

The services accept `Appointment` entities, not ViewModels. This keeps them decoupled from the presentation layer — a service shouldn't know about form binding or display attributes.

## 4. What would you change for production?

The current implementation is scoped to the assessment. For production:

**Security:**
- Enforce HTTPS (the project was scaffolded with `--no-https` for local simplicity)
- Set `Cookie.SecurePolicy = Always` and review `SameSite` settings
- Add rate limiting on the login endpoint
- Add CORS policy if any API consumers exist

**Data:**
- Remove auto-migration from startup — run migrations in a deployment pipeline
- Add database connection retry/resilience (Npgsql has built-in `EnableRetryOnFailure`)
- Add pagination to the appointments table
- Consider soft deletes if audit trail matters

**Observability:**
- Structured logging (Serilog or similar)
- Health check endpoints
- Request tracing

**Infrastructure:**
- Separate build and deploy stages in CI/CD
- Environment-specific config via secrets management (not appsettings)
- Container orchestration (Kubernetes or ECS) rather than bare Docker Compose

## 5. Why Razor Views instead of a SPA with React/Vue?

The spec asks for a CRUD application with two user flows: a patient submits a form, an admin manages a table. There are no requirements for real-time updates, complex client-side state, offline support, or rich interactivity.

A SPA would introduce:
- A separate frontend project with its own build pipeline
- An API layer with serialisation, CORS, and potentially JWT auth
- Client-side routing, state management, and HTTP client boilerplate
- Two deployment artifacts instead of one

Razor Views give us:
- A single deployable application
- Built-in anti-forgery, model binding, and validation
- Server-rendered HTML with no JavaScript framework dependency
- Faster development for form-heavy CRUD

The trade-off: if the UI needed real-time features (e.g., live appointment notifications) or complex interactivity, a SPA or at minimum Blazor would be justified. For this scope, server rendering is the simplest correct choice.
