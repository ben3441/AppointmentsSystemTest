# Acceptance Checklist

Use this checklist as the working definition of done.

## 1. Project setup

- [ ] Repository is public on GitHub
- [ ] Commit history is incremental and feature-based
- [ ] Application runs locally with documented setup steps
- [ ] Database can be created and migrated locally
- [ ] A seeded or manually inserted admin user is documented

## 2. Patient-facing appointment booking

- [ ] Public appointment booking page exists
- [ ] Patient can submit a new appointment without logging in
- [ ] Form contains:
  - [ ] Name
  - [ ] Appointment Date and Time
  - [ ] Desc
  - [ ] Contact Number
  - [ ] Email Address
- [ ] All fields are required
- [ ] Server-side validation is implemented
- [ ] Submitted appointment is saved in the database
- [ ] Newly created appointment is visible in the admin area
- [ ] User receives a clear success message after submission

## 3. Authentication

- [ ] Admin login page exists
- [ ] Login form contains email address and password
- [ ] Credentials are stored in the database
- [ ] Registration flow is not present
- [ ] Invalid credentials are rejected with a clear error
- [ ] Admin pages are protected and require authentication
- [ ] Logout is available and works

## 4. Admin appointments table

- [ ] Admin landing page shows appointments in a table
- [ ] Table is ordered by appointment date
- [ ] Table shows columns matching patient form fields
- [ ] Table includes an actions column
- [ ] Empty state is handled gracefully if no appointments exist

## 5. Approve feature

- [ ] Each appointment can be approved from the table
- [ ] Approval status is persisted in the database
- [ ] Approved rows are visually distinct via row colour change

## 6. Edit feature

- [ ] Each appointment can be opened in an edit screen
- [ ] Edit form contains the same fields as the patient form
- [ ] Existing values are pre-populated
- [ ] Changes are saved successfully
- [ ] Updated values are reflected back in the admin table

## 7. Delete feature

- [ ] Each appointment can be deleted
- [ ] Delete removes the appointment from the database
- [ ] Deleted appointment no longer appears in the admin table

## 8. Navigation and UX

- [ ] Navigation bar exists in the admin area
- [ ] Logout option is visible in navigation
- [ ] Validation messages are clear
- [ ] UI is simple and usable
- [ ] Tailwind is used if time permits

## 9. Engineering quality

- [ ] Code is readable and maintainable
- [ ] Controllers are not overloaded with business logic
- [ ] Reasonable separation exists between UI, business logic, and data access
- [ ] Passwords are hashed, not stored in plain text
- [ ] CSRF protection is enabled for forms
- [ ] Basic error handling is present

## 10. Nice-to-have items

- [ ] Tailwind styling
- [ ] Docker / Docker Compose setup
- [ ] Unit tests for key business logic

## 11. Submission readiness

- [ ] README explains local setup
- [ ] README explains how to run the app
- [ ] README explains how to apply migrations / initialise database
- [ ] README includes seeded admin credentials or setup path
- [ ] README includes assumptions and trade-offs
- [ ] Architecture decisions can be explained clearly in interview