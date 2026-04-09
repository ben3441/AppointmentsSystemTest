# SixBee HealthTech — Appointments System

A web application for managing patient appointment bookings. Built as a technical assessment for SixBee HealthTech.

## Stack

| Layer | Technology |
|-------|-----------|
| Backend | ASP.NET Core 9 MVC, Razor Views |
| Database | PostgreSQL 16 |
| ORM | Entity Framework Core 9 (code-first) |
| Auth | Cookie auth + `PasswordHasher<T>` |
| CSS | Tailwind CSS v4 |
| Tests | xUnit, EF Core InMemory |
| Infra | Docker Compose |

## Quick Start

### Option A: Docker Compose (recommended)

```bash
docker compose up --build
```

Open **http://localhost:5000**. Migrations and admin seeding run automatically.

### Option B: Local development

Prerequisites: [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0), [Node.js 18+](https://nodejs.org/), [Docker](https://www.docker.com/)

```bash
# 1. Start PostgreSQL
docker compose up db -d

# 2. Build CSS
npm install && npm run css:build

# 3. Run the app
cd src/SixBee.App && dotnet run
```

Open **http://localhost:5043** (or the port shown in console output).

### Run tests

```bash
dotnet test
```

## Admin Credentials

Seeded on first run — no registration flow exists.

| Field    | Value              |
|----------|--------------------|
| Email    | admin@sixbee.co.uk |
| Password | Admin123!          |

## Key Routes

| Route | Access | Purpose |
|-------|--------|---------|
| `/` | Public | Patient appointment booking form |
| `/booking/success` | Public | Submission confirmation |
| `/account/login` | Public | Admin login |
| `/admin` | Authenticated | Appointments table (approve, edit, delete) |
| `/admin/edit/{id}` | Authenticated | Edit appointment form |

## Database

Development connection string (`appsettings.Development.json`):

```
Host=localhost;Port=5432;Database=sixbee;Username=sixbee;Password=sixbee_dev
```

Migrations apply automatically on startup. Manual commands:

```bash
dotnet ef database update --project src/SixBee.App
dotnet ef migrations add <Name> --project src/SixBee.App
```

## Project Structure

```
src/SixBee.App/
  Controllers/     BookingController, AccountController, AdminController
  Models/          Appointment, AdminUser, AppointmentStatus
  ViewModels/      AppointmentFormViewModel, LoginViewModel
  Services/        AppointmentService, AuthService (+ interfaces)
  Data/            AppDbContext, SeedData, Migrations/
  Views/           Razor views per controller + shared layout

tests/SixBee.App.Tests/
  Services/        AppointmentService tests (7 tests)
  ViewModels/      AppointmentFormViewModel validation tests (4 tests)
  Utilities/       ClinicTime timezone conversion tests (2 tests)
```

## Assumptions and Trade-offs

1. **No ASP.NET Core Identity** — Identity scaffolds 7+ tables for user/role management. For one admin user with no registration, `PasswordHasher<T>` + cookie middleware is simpler, still framework-native, and easier to explain.

2. **No repository pattern** — `DbSet<T>` already provides repository semantics. A wrapper adds indirection without value at this scale.

3. **Service layer accepts entities, not ViewModels** — Controllers map ViewModels to domain entities before calling services. This keeps the service layer decoupled from the presentation layer.

4. **Hard deletes** — The spec says "removes the appointment". Soft deletes would add complexity without a stated requirement.

5. **No pagination** — Not in the spec. All appointments render in a single table.

6. **Auto-migration on startup** — Appropriate for development and assessment. In production, migrations would run in a deployment pipeline.

7. **Server-rendered only** — No SPA, no JavaScript framework. Razor views keep the stack simple and fully functional without client-side rendering.

8. **UTC storage, UK local input/display** — Appointments are stored in UTC, but form entry and admin display are converted to West Yorkshire local time to avoid BST/GMT drift.

## Further Reading

- [Assessment specification](docs/assessment-spec.md)
- [Acceptance checklist](docs/acceptance-checklist.md)
- [Architecture plan](docs/architecture-plan.md)
- [Architecture notes (interview prep)](docs/architecture-notes.md)
