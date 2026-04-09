# SixBee HealthTech — Appointments System

A simple web application for managing patient appointment bookings. Built as a technical assessment for SixBee HealthTech.

## Stack

- **ASP.NET Core 9 MVC** with Razor Views
- **PostgreSQL** (via Docker)
- **Entity Framework Core 9** (code-first migrations)
- **Cookie-based authentication** with `PasswordHasher<T>`
- **Tailwind CSS v4** for styling
- **Docker Compose** for local setup
- **xUnit** for unit tests

## Quick Start (Docker Compose)

The fastest way to run the app:

```bash
docker compose up --build
```

This starts both PostgreSQL and the application. The app is available at **http://localhost:5000**.

Migrations and admin seeding run automatically on startup.

## Local Development Setup

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Node.js 18+](https://nodejs.org/) (for Tailwind CSS)
- [Docker](https://www.docker.com/) (for PostgreSQL)

### 1. Start PostgreSQL

```bash
docker compose up db -d
```

### 2. Install npm dependencies and build CSS

```bash
npm install
npm run css:build
```

### 3. Run the application

```bash
cd src/SixBee.App
dotnet run
```

The app starts at **http://localhost:5062** (or the port shown in console output).

### 4. Run tests

```bash
dotnet test
```

## Database

### Connection string

Development connection string (configured in `appsettings.Development.json`):

```
Host=localhost;Port=5432;Database=sixbee;Username=sixbee;Password=sixbee_dev
```

### Migrations

Migrations run automatically on startup. To apply manually:

```bash
dotnet ef database update --project src/SixBee.App
```

To add a new migration:

```bash
dotnet ef migrations add MigrationName --project src/SixBee.App
```

## Admin Credentials

A default admin user is seeded on first run:

| Field    | Value                |
|----------|----------------------|
| Email    | admin@sixbee.co.uk   |
| Password | Admin123!            |

## Features

### Patient Booking (Public)
- Appointment booking form at `/`
- All fields required with server-side validation
- Past dates rejected
- Success confirmation after submission

### Admin Area (Protected)
- Login at `/account/login`
- Appointments table ordered by date at `/admin`
- Approve appointments (row turns green)
- Edit appointments (pre-populated form)
- Delete appointments (with confirmation)
- Nav bar with logout

## Project Structure

```
src/SixBee.App/
  Controllers/        BookingController, AccountController, AdminController
  Models/             Appointment, AdminUser, AppointmentStatus
  ViewModels/         BookingFormViewModel, LoginViewModel, AppointmentEditViewModel
  Services/           AppointmentService, AuthService
  Data/               AppDbContext, SeedData, Migrations
  Views/              Razor views for each controller

tests/SixBee.App.Tests/
  Services/           AppointmentService tests
  ViewModels/         BookingFormViewModel validation tests
```

## Assumptions and Trade-offs

1. **No ASP.NET Core Identity** — Identity scaffolds 7+ tables and extensive plumbing. For a single admin user with no registration, `PasswordHasher<T>` + cookie middleware is simpler, fully framework-native, and easier to explain.

2. **No repository pattern** — EF Core's `DbSet<T>` already provides repository semantics. An extra abstraction layer adds no value for this scope.

3. **Hard deletes** — The spec says "removes the appointment". No soft-delete mechanism is implemented.

4. **No pagination** — Not required by the spec. The table shows all appointments.

5. **Auto-migration on startup** — Suitable for a development/assessment context. In production, migrations would be applied via a deployment pipeline.

6. **Single admin user seeded** — No registration flow as per the spec. Additional admins would require direct database insertion.

7. **Server-rendered only** — Razor views with no JavaScript framework. Keeps complexity low and the app fully functional without client-side rendering.
