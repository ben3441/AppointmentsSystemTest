## CLAUDE.md

# Project context

This repository is for a technical assessment for SixBee HealthTech.

Read these files before making changes:

- `docs/assessment-spec.md`
- `docs/acceptance-checklist.md`
- `docs/architecture-plan.md`

Use them as the source of truth.

## Delivery priorities

Optimise for:

1. meeting the core requirements fully
2. simple, maintainable code
3. clear separation of concerns
4. easy local setup
5. small, reviewable commits

Do not over-engineer.
Do not introduce unnecessary abstractions.
Do not add features that are not justified by the brief unless they are very small and clearly beneficial.

## Chosen architecture

Build this as a modular monolith.

Preferred stack:

- ASP.NET Core 9 MVC
- Razor Views
- PostgreSQL
- Entity Framework Core
- Cookie-based authentication
- Tailwind CSS
- Docker Compose

If a change to the stack is proposed, explain why before making it.

## Functional scope

Implement:

- public patient appointment form
- admin login
- admin appointments table ordered by appointment date
- approve appointment
- edit appointment
- delete appointment
- logout
- seeded admin user

Required appointment fields:

- Name
- Appointment Date and Time
- Desc
- Contact Number
- Email Address

All are required.

## Data rules

All appointment fields must be server-side validated.

Use these rules unless there is a strong reason not to:

- email must be valid format
- appointment datetime must be valid
- new appointments default to `Pending`
- appointments in the past should be rejected
- store created/updated timestamps

## Security rules

Never store plain text passwords.
Use framework password hashing.
Protect all admin routes.
Use anti-forgery protection for forms.
Prefer built-in framework features over third-party auth packages.

## Code style

Keep controllers thin.
Put business logic into services or clearly isolated application logic.
Prefer clear naming over clever abstractions.
Avoid premature generalisation.
Keep classes and methods focused.
Use view models where helpful for forms and views.
Keep the implementation easy to explain in an interview.

## Workflow expectations

For any non-trivial task:

1. inspect the repo first
2. propose a short plan
3. implement the smallest sensible change
4. run verification commands
5. summarise what changed

Always report:

- files changed
- commands run
- whether verification passed
- any assumptions or limitations

## Verification expectations

Before considering a task complete:

- run build
- run tests relevant to the change
- run formatting/linting if configured
- confirm which acceptance checklist items are now satisfied

If something cannot be verified locally, say so explicitly.

## Git expectations

Commit after each meaningful feature.
Use conventional commit messages, e.g. `feat: add appointment approval action`.
Keep commits small and logically grouped.

If asked for commit suggestions, propose one commit per coherent feature.

## README expectations

Keep the README up to date with:

- stack
- setup steps
- Docker instructions
- migration / database initialisation steps
- seeded admin credentials
- assumptions and trade-offs

## Constraints

This is an assessment project, not a production healthcare platform.

Prefer:
- completeness
- simplicity
- maintainability
- explainability

Avoid:
- microservices
- SPA + API split unless explicitly requested
- advanced infrastructure
- unnecessary design patterns
- speculative future-proofing