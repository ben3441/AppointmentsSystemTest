
# Architecture Plan

## Goal

Deliver a clean, simple web application that satisfies the SixBee HealthTech assessment requirements without unnecessary complexity.

The implementation should prioritise:

1. meeting the core requirements
2. clarity of code
3. maintainability
4. ease of local setup
5. easy explanation in interview

## Chosen architecture

The application will be implemented as a **modular monolith**.

This is the most appropriate choice for the assessment because:

- the domain is small
- there is one main user workflow for patients and one for admins
- no external integrations are required
- a single deployable app reduces complexity
- it is easier to explain and faster to deliver than a split SPA/API architecture

## Proposed stack

- **ASP.NET Core 8 MVC**
- **Razor Views**
- **PostgreSQL**
- **Entity Framework Core**
- **Cookie-based authentication**
- **Tailwind CSS**
- **Docker Compose**

## Why this stack

### ASP.NET Core MVC
- strong fit for CRUD-style applications
- fast to scaffold and structure
- built-in support for authentication, validation, DI, and anti-forgery
- avoids unnecessary frontend complexity

### Razor Views
- ideal for a server-rendered assessment app
- simpler than introducing React/Vue for this scope
- reduces moving parts

### PostgreSQL
- reliable relational database
- easy to run in Docker
- excellent support with EF Core

### Entity Framework Core
- fast development speed
- migrations support
- clear repository/service patterns if needed
- suitable for simple relational modelling

### Cookie auth
- simplest suitable auth mechanism for a small internal admin area
- no need for JWT or OAuth in this assessment

### Tailwind
- fast styling
- helps produce a clean UI without investing in a bespoke CSS system

## High-level modules

### 1. Public booking module
Responsibilities:
- render patient appointment form
- validate input
- create pending appointments
- show success feedback

### 2. Admin authentication module
Responsibilities:
- render login page
- authenticate admin user
- protect admin routes
- provide logout

### 3. Admin appointments module
Responsibilities:
- list appointments in date order
- approve appointments
- edit appointments
- delete appointments

### 4. Persistence module
Responsibilities:
- entity mapping
- migrations
- seeding
- database access

## Proposed folder structure

```text
src/
  SixBee.App/
    Controllers/
    Views/
    Models/
    ViewModels/
    Services/
    Data/
    Auth/
    wwwroot/
    Program.cs

tests/
  SixBee.App.Tests/

docs/
  assessment-spec.md
  acceptance-checklist.md
  architecture-plan.md