# SixBee HealthTech Technical Assessment

## Context

This repository is for a technical assessment for a fictitious client, SixBee HealthTech.

The exercise is intended to evaluate:

- problem solving
- code quality
- system design
- maintainability
- ability to justify architectural decisions

It is **not** intended to represent a fully production-ready healthcare system.

## Overview

SixBee HealthTech is a healthcare technology company operating in West Yorkshire.

Currently, appointments are managed manually over the phone and entered by a practice receptionist.

The goal of this assessment is to automate that process.

## Core aims

Build a system that:

- automates a patient appointment booking process
- provides a patient-facing appointment form
- provides a simple admin area behind a login screen
- displays appointments in a table ordered by date
- allows appointments to be edited and approved

## Technology requirements

Preferred backend stacks:

- .NET
- PHP
- Node.js

Also accepted:

- Java
- Python

Supported databases:

- MySQL
- MSSQL
- PostgreSQL

## Nice to have

- Tailwind styling
- containerised setup, e.g. Docker / Docker Compose
- unit tests

## Functional requirements

### Patient-facing form

Create a simple public form that submits and saves appointment data to a database.

The saved appointment data must later be visible in the admin area.

#### Required fields

- Name (required)
- Appointment Date and Time (required)
- Desc (required)
- Contact Number (required)
- Email Address (required)

### Admin area

The admin area must be protected behind a login system.

#### Authentication requirements

The login form must include:

- Email Address
- Password

A registration flow is **not** required.

Credentials should be stored in the database.

This can be implemented by either:

- manually inserting a user into the database
- creating a seeder to populate a user during setup

### Admin features

#### Appointments table

Provide a simple table listing all appointments.

Requirements:

- ordered by appointment date
- columns should match the patient form fields

#### Actions column

Each appointment row should include:

- Approve
- Edit
- Delete

##### Approve

- can be a tick icon or button
- when approved, the row should change colour

##### Edit

- opens an edit screen
- form contains the same fields as the patient form
- fields are pre-populated
- changes save and are reflected in the table

##### Delete

- removes the appointment

### Navigation

Include a navigation bar.

Provide a logout option.

## Source control requirements


Commit regularly after completing each feature.

Commit history should clearly show progress.

Timestamps are important to show how long each section took.

If breaks are taken:

- create a commit marking the start of the break
- create another commit when work resumes

## Delivery expectations

Use judgement to make the solution:

- functional for users
- maintainable for developers
- easy to extend in future
- create a clear Readme.md with steps to debug locally

Use of coding agents is allowed, but all architectural and implementation decisions must be explainable and justifiable.

## Guidance

Prioritise meeting the core requirements.

Avoid over-engineering.