# Repository Guidelines

## Project Overview

This repository contains a web application for a multi-brand motorcycle dealership.

The public website allows visitors to browse motorcycles available from the dealership, view detailed specifications, filter the catalog, and contact the dealership for additional information.

The application is organized as a separated frontend and backend architecture:

* `frontend/`: Angular 21 single-page application written in TypeScript and styled with Tailwind CSS.
* `backend/Showroom/`: ASP.NET Core application targeting `.NET 10`, intended to expose REST APIs consumed by the Angular frontend.
* PostgreSQL: relational database used to persist motorcycles, brands, categories, images, and dealership-related data.

Keep frontend, backend, and persistence responsibilities clearly separated.

## Functional Scope

The initial public-facing scope includes:

* Motorcycle catalog.
* Motorcycle detail page.
* Filtering and search.
* Multi-brand support.
* Motorcycle images.
* Technical specifications.
* Price and availability status.
* Contact request or dealership contact information.
* Responsive layouts for mobile, tablet, and desktop.

Possible future extensions may include:

* Administration area for dealership staff.
* Authentication and authorization.
* Motorcycle creation, editing, and removal.
* Image upload management.
* Used and new motorcycle classification.
* Featured motorcycles.
* Customer inquiry management.

Do not implement future extensions unless explicitly requested.

## Project Structure & Module Organization

### Frontend

Main frontend code belongs in:

```text
frontend/src/
```

Follow the existing Angular structure and keep responsibilities separated:

```text
frontend/src/app/
├── core/          # singleton services, interceptors, configuration
├── shared/        # reusable components, pipes, directives, utilities
├── features/      # feature-specific pages, components, and services
├── models/        # frontend interfaces and types
└── app.routes.ts  # application routes
```

When adding a new feature, prefer a dedicated folder under:

```text
frontend/src/app/features/
```

Example:

```text
frontend/src/app/features/motorcycles/
├── components/
├── pages/
├── services/
└── models/
```

Static files belong in:

```text
frontend/public/
```

Do not edit generated directories such as:

```text
frontend/node_modules/
frontend/dist/
```

### Backend

Backend code belongs in:

```text
backend/Showroom/
```

Prefer a REST API architecture consumed by the Angular frontend.

Use the following organization as the application grows:

```text
backend/Showroom/
├── Controllers/   # HTTP endpoints and transport concerns
├── DTOs/          # API request and response contracts
├── Models/        # domain and persistence entities
├── Data/          # DbContext and database configuration
├── Services/      # application logic
├── Migrations/    # Entity Framework Core migrations
├── Program.cs
└── appsettings.json
```

Keep controllers thin. Business logic belongs in services rather than controllers.

Do not expose persistence entities directly through public API endpoints when DTOs provide a safer and more stable contract.

Do not edit generated output:

```text
backend/Showroom/bin/
backend/Showroom/obj/
```

### Database

Use PostgreSQL as the relational database.

Use Entity Framework Core with the PostgreSQL provider for persistence and migrations.

Database configuration belongs in:

```text
backend/Showroom/appsettings.json
backend/Showroom/appsettings.Development.json
```

Use local environment variables or .NET user secrets for credentials.

Never commit real database passwords, production connection strings, or secrets.

## Initial Domain Model

Use the following concepts as the initial domain vocabulary. Extend the model only when required by an explicit feature.

### Motorcycle

A motorcycle should support the fields required by the catalog, such as:

* Identifier.
* Brand.
* Model name.
* Version or trim.
* Category.
* Engine displacement.
* Power.
* Model year.
* Mileage when relevant.
* New or used classification.
* Price.
* Availability status.
* Description.
* Technical specifications.
* Featured status when explicitly required.
* Creation and update timestamps.

### Brand

A motorcycle brand should be represented as a separate entity rather than duplicated as arbitrary text when persisted.

Example brands:

* Honda.
* Yamaha.
* Kawasaki.
* Suzuki.
* Ducati.
* BMW.
* KTM.
* Triumph.
* Aprilia.
* Moto Guzzi.

Do not hardcode this example list into application logic unless explicitly requested.

### Category

Categories may include concepts such as:

* Naked.
* Sport.
* Touring.
* Adventure.
* Cruiser.
* Scooter.
* Enduro.
* Motard.

Represent categories consistently. Do not duplicate equivalent values across the database.

### Motorcycle Image

A motorcycle may have multiple images.

Support:

* Image URL or stored path.
* Display order.
* Main image designation.
* Alternative text for accessibility.

Do not store binary image content directly in PostgreSQL unless explicitly requested.

## Build, Test, and Development Commands

Run commands from the relevant application directory.

### Frontend

Install dependencies:

```powershell
cd frontend
npm install
```

Start the Angular development server:

```powershell
cd frontend
npm start
```

Expected local URL:

```text
http://localhost:4200/
```

Create a production build:

```powershell
cd frontend
npm run build
```

Run frontend tests:

```powershell
cd frontend
npm test
```

Run linting only if a lint script exists in `frontend/package.json`:

```powershell
cd frontend
npm run lint
```

### Backend

Restore dependencies:

```powershell
cd backend/Showroom
dotnet restore
```

Build the backend:

```powershell
cd backend/Showroom
dotnet build
```

Start the backend:

```powershell
cd backend/Showroom
dotnet run
```

Run backend tests after a test project has been created:

```powershell
dotnet test
```

### Database Migrations

Create a migration only after reviewing the entity and schema impact:

```powershell
cd backend/Showroom
dotnet ef migrations add <MigrationName>
```

Apply migrations only to a local development database unless explicitly requested:

```powershell
cd backend/Showroom
dotnet ef database update
```

Never run destructive database commands without explicit authorization.

## Frontend Coding Rules

* Use Angular standalone components unless the existing repository clearly follows a different pattern.
* Use TypeScript strict typing.
* Avoid `any` unless there is a documented and unavoidable reason.
* Use Angular dependency injection for services.
* Keep components focused on presentation and interaction.
* Move API access and reusable business logic into services.
* Reuse shared components instead of duplicating markup.
* Use semantic HTML.
* Preserve keyboard navigation.
* Associate labels with form fields.
* Provide meaningful alternative text for motorcycle images.
* Implement loading, empty, success, and error states where relevant.
* Design for mobile, tablet, and desktop layouts.
* Use Tailwind CSS utilities consistently.
* Avoid custom CSS when Tailwind utilities provide a clear solution.
* Do not add a second styling framework unless explicitly requested.

Frontend formatting is defined by:

```text
frontend/.editorconfig
```

Follow existing formatting rules, including:

* UTF-8 encoding.
* Spaces.
* 2-space indentation.
* Final newline.
* Single quotes in TypeScript.

## Backend Coding Rules

* Follow standard ASP.NET Core conventions.
* Use PascalCase for types and public members.
* Use camelCase for locals and parameters.
* Prefer one public class per file.
* Keep controllers thin.
* Use dependency injection.
* Use asynchronous database operations when available.
* Use DTOs for public API contracts.
* Validate incoming requests.
* Return appropriate HTTP status codes.
* Keep application logic out of `Program.cs`.
* Do not hardcode secrets, URLs, credentials, or environment-specific values.
* Preserve backward compatibility unless a breaking change is explicitly approved.
* Document API contract changes that affect the frontend.

## Database Rules

* Use PostgreSQL-compatible types and queries.
* Use Entity Framework Core migrations for schema evolution.
* Review migrations before applying them.
* Never assume that a database is empty.
* Avoid destructive migrations unless explicitly approved.
* Prefer reversible migrations.
* Add foreign keys and constraints when they protect data integrity.
* Add indexes only when justified by expected query patterns.
* Evaluate indexes for catalog filters such as brand, category, availability, and price when implementing those features.
* Keep rollback implications explicit.
* Do not store credentials in committed files.

## Testing Guidelines

### Frontend

Frontend tests live beside source files as:

```text
*.spec.ts
```

Keep this pattern for new components and services.

Add or update tests when changing behavior.

Run:

```powershell
cd frontend
npm test
npm run build
```

### Backend

No backend test project currently exists.

When backend behavior changes materially, add a dedicated test project rather than relying exclusively on manual verification.

Prefer:

* Unit tests for services.
* Integration tests for API endpoints.
* Validation tests.
* Persistence tests when database behavior matters.

Run:

```powershell
dotnet test
```

### Regression Safety

When fixing a defect:

1. Reproduce the issue.
2. Add a regression test when practical.
3. Implement the smallest safe fix.
4. Run the relevant focused tests.
5. Run the broader build and test commands when available.

## Agent Coordination Rules

Use specialized agents only when their scope is relevant.

### Backend Agent

Use the backend agent for:

* REST endpoints.
* Controllers.
* Services.
* DTOs.
* Validation.
* Error handling.
* Authentication and authorization when introduced.
* Backend integrations.

Coordinate with the database agent before changing persistent entities or migrations.

### Frontend Agent

Use the frontend agent for:

* Angular pages and components.
* Routing.
* Forms.
* API integration.
* Loading and error states.
* Responsive layouts.
* Accessibility implementation.
* Tailwind CSS usage.

Ask the UI/UX agent for recommendations when interaction design is ambiguous.

### UI/UX Agent

Use the UI/UX agent in read-only mode for:

* User flows.
* Information hierarchy.
* Responsive design.
* Accessibility.
* Catalog usability.
* Filter ergonomics.
* Motorcycle detail page structure.
* Contact flow usability.

The UI/UX agent should provide implementation-ready acceptance criteria rather than modifying application code.

### Database Agent

Use the database agent in read-only mode before:

* Adding or changing persistent entities.
* Creating migrations.
* Adding relationships.
* Adding indexes.
* Changing nullability.
* Introducing destructive operations.

The database agent should report schema impact, risks, rollback strategy, and recommended validation steps.

### Testing Agent

Use the testing agent for:

* Unit tests.
* Integration tests.
* Frontend tests.
* Regression tests.
* Verification commands.
* Coverage gaps.

Avoid concurrent edits to the same files by multiple agents.

## Security & Configuration

Keep secrets out of source control.

Use:

* Environment variables.
* `.NET user-secrets`.
* Local development configuration excluded from Git when it contains credentials.

Never commit:

* Real PostgreSQL credentials.
* Production connection strings.
* API keys.
* Access tokens.
* Personal customer information.
* Uploaded private documents.

Validate user-controlled input on the backend even when frontend validation is present.

Do not expose stack traces or sensitive internal information in production API responses.

## Git Safety

Before editing:

```powershell
git status
```

Do not discard existing uncommitted changes.

Do not commit, push, merge, rebase, reset, or delete branches unless explicitly requested.

After editing:

```powershell
git diff
git status
```

Keep unrelated files untouched.

## Definition of Done

A task is complete only when:

* The requested behavior is implemented.
* Existing conventions are respected.
* Relevant frontend and backend builds pass.
* Relevant tests pass or unavailable tests are clearly reported.
* API changes affecting another layer are documented.
* Database changes include migration impact and rollback considerations.
* Loading, empty, and error states are handled when relevant.
* Responsive behavior is considered for user-facing changes.
* Accessibility implications are considered for user-facing changes.
* Secrets are not committed.
* Unrelated files remain untouched.
* Changed files and executed validation commands are summarized.
