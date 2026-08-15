# Library Management System API

A RESTful Library Management System built with **ASP.NET Core 9**, **Entity Framework Core**, and **SQL Server**, using clean layered architecture, JWT authentication with three roles (Administrator, Librarian, Staff), and a full audit trail of user activity.

Built as a technical assessment for Code81.

---

## Architecture

The solution follows **layered architecture** with strict dependency direction (outer layers depend on inner layers, never the reverse):

```
LibraryManagementSystem.API              → Controllers, middleware, Program.cs (composition root)
        ↓ depends on
LibraryManagementSystem.Infrastructure   → EF Core, ASP.NET Identity, JWT, service implementations
        ↓ depends on
LibraryManagementSystem.Application      → DTOs, service interfaces, custom exceptions
        ↓ depends on
LibraryManagementSystem.Domain           → Entities, enums - zero dependencies
```

**Why no Repository/Unit of Work pattern:** EF Core's `DbContext` already *is* a Unit of Work (`SaveChanges()` commits all tracked changes as one transaction) and `DbSet<T>` already *is* a repository (`Add`, `Find`, `Remove`, and it's `IQueryable`). Wrapping a generic `IRepository<T>` around EF Core duplicates functionality it already provides, and you typically end up exposing `IQueryable` from the "repository" anyway to support filtering - which defeats the point of hiding EF Core in the first place. Instead, service implementations (in Infrastructure) inject `AppDbContext` directly. Application still stays free of any EF Core reference - it only defines the service *interfaces* (`IBookService`, etc.) and DTOs, so controllers depend on abstractions, not concrete implementations.

A visual data model is in [`docs/ERD.md`](docs/ERD.md).

## Tech Stack

| Concern | Choice |
|---|---|
| Framework | ASP.NET Core 9 Web API |
| ORM | Entity Framework Core 9 (Code-First) |
| Database | SQL Server |
| Auth | ASP.NET Core Identity + JWT (access + rotating refresh tokens) |
| Mapping | AutoMapper |
| Logging | Serilog (console + rolling file) |
| API docs | Swagger / OpenAPI with JWT bearer support |
| Testing | xUnit, FluentAssertions, EF Core InMemory |

## Getting Started

**Prerequisites:** .NET 9 SDK, SQL Server (Express/full/LocalDB), Visual Studio 2022+.

1. Update `ConnectionStrings:DefaultConnection` in `LibraryManagementSystem.API/appsettings.json` to point at your SQL Server instance.
2. In Package Manager Console, set Default project to `LibraryManagementSystem.Infrastructure`, run:
   ```
   Update-Database
   ```
   (This applies the EF Core migration and creates every table. `sql/01_schema.sql` is provided as a readable, standalone snapshot of the same schema for reviewers who'd rather not run the app - **don't run it against a database the migration already created**, it'll error on duplicate tables.)
3. Set `LibraryManagementSystem.API` as the startup project, run (F5). Swagger opens automatically.
4. Roles (`Administrator`, `Librarian`, `Staff`) and a bootstrap Administrator account are seeded automatically on first run, from the `Seed` section of `appsettings.json`:
   - Email: `admin@library.local`
   - Password: `ChangeMe123!`
5. Log in via `/api/auth/login` in Swagger, click **Authorize**, paste the returned access token, and the rest of the API is usable interactively.
6. Optionally load sample catalog data (categories/publishers/authors/books/members) by running `sql/02_seed_data.sql` against the created database.

**Before any real deployment**, override the placeholder values in `appsettings.json` (`Jwt:Secret`, `ConnectionStrings`, `Seed:AdminPassword`) via environment variables or user-secrets - never commit real secrets.

## Role Permissions

| Action | Administrator | Librarian | Staff |
|---|:---:|:---:|:---:|
| View catalog | Yes | Yes | Yes |
| Manage catalog (books/authors/categories/publishers) | Yes | Yes | No |
| Manage members | Yes | Yes | Read-only |
| Process borrow/return | Yes | Yes | Yes |
| View activity log | Yes | Yes | No |
| Manage system users | Yes | No | No |

## API Overview

All endpoints return `{ success, message, data, errors }`.

| Resource | Endpoints |
|---|---|
| Auth | `POST /api/auth/login`, `/refresh`, `/revoke`, `/change-password` |
| Users (system accounts) | Full CRUD at `/api/users` (Administrator only) |
| Books | Full CRUD at `/api/books`, paginated, filterable (`?search=&categoryId=&authorId=&availableOnly=true`) |
| Authors / Categories / Publishers | Full CRUD |
| Members | Full CRUD at `/api/members`, paginated |
| Borrowing | `POST /api/borrowing/borrow`, `POST /api/borrowing/{id}/return`, `GET /api/borrowing` (filterable by `memberId`, `overdueOnly`) |
| Activity Logs | `GET /api/activitylogs` (Administrator/Librarian) |

## Design Decisions

**Availability is `AvailableCopies > 0`, computed, not a stored status column.** A separate stored "in/out" flag alongside a copy count creates two sources of truth that can drift apart (a bug where the count updates but the flag doesn't). Deriving it makes that bug structurally impossible.

**Soft delete for catalog/member data.** `Book`, `Author`, `Category`, `Publisher`, `Member` carry an `IsDeleted` flag filtered out via EF Core global query filters, rather than being physically removed - this preserves referential integrity for historical `BorrowingTransaction` rows even after a book or member is "deleted." Every delete endpoint also explicitly blocks deletion while active relationships exist (e.g., can't delete a book with copies currently on loan).

**JWT access tokens are short-lived (15 min) with rotating refresh tokens (7 days).** Refresh tokens are stored server-side and revoked/replaced on each use, so a stolen refresh token is only usable once before the legitimate user's next refresh attempt reveals the theft (their token was already rotated).

**Every state-changing request writes to `ActivityLog`** via a `[LogActivity]` action filter - who did what, to which entity, from which IP, and when. A working CRUD API is table stakes; being able to answer "who changed this record and when" is what an audit-focused review is more likely to actually check for.

**Borrowing limits and fine calculation live in `BorrowingService`**, not the database, so they're unit-testable and configurable (`Library:DefaultLoanPeriodDays`, `Library:FinePerDayOverdue` in `appsettings.json`) rather than hardcoded magic numbers.

## Testing

`LibraryManagementSystem.Tests` covers `BorrowingService` - the class with the actual business rules (borrow limits, availability checks, fine calculation, double-return prevention) - against EF Core's InMemory provider. Run via Visual Studio Test Explorer or `dotnet test`.

## Assumptions

- "System users" (Administrator/Librarian/Staff, who operate the system) and "Members" (who borrow books) are separate tables - a member is never also a login account, since role-based access was scoped to staff operating the system.
- One `BorrowingTransaction` row represents one physical copy on loan; a member can't hold two simultaneous unreturned loans of the same book.
- Fine amount and default loan period are configurable rather than hardcoded.

## Known Limitations

- No Docker/containerization included - not verified working given the assessment timeline, so it's left out rather than included unverified.
- EF Core migration files aren't committed (they're environment-specific and regenerate from the model); `sql/01_schema.sql` is provided as a reviewable, runnable snapshot of the same schema instead.
