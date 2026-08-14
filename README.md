# AssetMS Backend

RARAS Technologies — Organization Asset Management System  
.NET 8 Web API · Clean Architecture · PostgreSQL · Entity Framework Core · JWT

---

## Table of Contents

1. [Architecture Overview](#architecture-overview)
2. [Technology Stack](#technology-stack)
3. [Prerequisites](#prerequisites)
4. [PostgreSQL Setup](#postgresql-setup)
5. [Environment Configuration](#environment-configuration)
6. [Database Migrations](#database-migrations)
7. [Seed Data](#seed-data)
8. [Running the API](#running-the-api)
9. [Running Tests](#running-tests)
10. [Swagger / OpenAPI](#swagger--openapi)
11. [Sample User Accounts](#sample-user-accounts)
12. [Role & Permission Model](#role--permission-model)
13. [File Storage Configuration](#file-storage-configuration)
14. [Major Design Decisions](#major-design-decisions)
15. [Known Limitations](#known-limitations)
16. [Future Improvements](#future-improvements)

---

## Architecture Overview

```
src/
├── AssetMS.Domain/          # Entities, Enums, Exceptions — no dependencies
├── AssetMS.Application/     # Services, DTOs, Interfaces — depends on Domain
├── AssetMS.Infrastructure/  # EF Core, Identity, JWT, File Storage — depends on Application
└── AssetMS.API/             # Controllers, Middleware, Program.cs — depends on all

tests/
├── AssetMS.Tests.Unit/         # Pure domain/business rule tests
└── AssetMS.Tests.Integration/  # WebApplicationFactory-based API tests
```

The project follows **Clean Architecture**:
- Domain has zero external dependencies
- Application defines interfaces; Infrastructure implements them
- Controllers are thin — all business logic lives in Application services
- Authorization is enforced independently at every API endpoint

---

## Technology Stack

| Component | Technology |
|-----------|-----------|
| Runtime | .NET 8 |
| Web API | ASP.NET Core 8 |
| ORM | Entity Framework Core 8 |
| Database | PostgreSQL (via Npgsql) |
| Identity | ASP.NET Core Identity |
| Authentication | JWT Bearer tokens |
| Validation | FluentValidation |
| API Docs | Swagger / Swashbuckle |
| Testing | xUnit + FluentAssertions + Moq |

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)
- [PostgreSQL 15+](https://www.postgresql.org/download/)
- [dotnet-ef tool](https://www.nuget.org/packages/dotnet-ef) — install with:
  ```bash
  dotnet tool install --global dotnet-ef --version 8.0.8
  ```

---

## PostgreSQL Setup

**Quick Start:** See [DATABASE-SETUP.md](DATABASE-SETUP.md) for complete instructions.

### Option 1: Import Complete Database (Recommended)

```bash
# Create database
psql -U postgres -c "CREATE DATABASE assetms;"

# Import schema + sample data
psql -U postgres -d assetms -f database-export.sql
```

The export includes all tables, indexes, sample data, and test accounts.

### Option 2: Use EF Core Migrations

```bash
# Create empty database
psql -U postgres -c "CREATE DATABASE assetms;"

# Run migrations
dotnet ef database update \
  --project src/AssetMS.Infrastructure \
  --startup-project src/AssetMS.API

# Seed sample data
cd src/AssetMS.API && dotnet run -- --seed
```

### Connection Configuration

Default connection:
```
Host=localhost; Database=assetms; Username=postgres; Password=password
```

Update in `appsettings.Development.json` or via environment variables.

---

## Environment Configuration

Sensitive configuration uses environment-specific `appsettings` files.  
**Never commit real production secrets.**

### Development (already configured)

`src/AssetMS.API/appsettings.Development.json` is pre-populated for local development:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=assetms;Username=postgres;Password=password"
  },
  "JwtSettings": {
    "Key": "DEV_SECRET_KEY_CHANGE_IN_PRODUCTION_MUST_BE_AT_LEAST_32_CHARS_LONG",
    "Issuer": "AssetMS.API",
    "Audience": "AssetMS.Client",
    "ExpiryHours": "8"
  },
  "FileStorage": {
    "LocalPath": "uploads"
  }
}
```

### Production

Set environment variables or use a `appsettings.Production.json` (not committed):

```bash
export ConnectionStrings__DefaultConnection="Host=prod-host;Database=assetms;Username=...;Password=..."
export JwtSettings__Key="<strong-random-key-at-least-32-chars>"
```

---

## Database Migrations

From the solution root:

```bash
# Apply all migrations
dotnet ef database update \
  --project src/AssetMS.Infrastructure \
  --startup-project src/AssetMS.API

# Create a new migration (when entities change)
dotnet ef migrations add <MigrationName> \
  --project src/AssetMS.Infrastructure \
  --startup-project src/AssetMS.API \
  --output-dir Persistence/Migrations
```

---

## Seed Data

Seed data runs automatically when the application starts in **Development** mode, or when you pass `--seed`:

```bash
dotnet run --project src/AssetMS.API -- --seed
```

The seeder creates:
- Roles: Administrator, Manager, Viewer
- Sample users (see below)
- Organization hierarchy
- Asset categories
- 7 sample assets with history records

### Sample Documents

The `sample-data/uploads/` folder contains document files referenced in the database export. After importing the database:

```bash
cp -r sample-data/uploads/ src/AssetMS.API/uploads/
```

See `sample-data/README.md` for details.

---

## Running the API

```bash
cd src/AssetMS.API
dotnet run
```

The API starts on `http://localhost:5000` (HTTP) and `https://localhost:5001` (HTTPS).

---

## Running Tests

```bash
# Unit tests
dotnet test tests/AssetMS.Tests.Unit

# Integration tests
dotnet test tests/AssetMS.Tests.Integration

# All tests
dotnet test
```

---

## Swagger / OpenAPI

Available at: **http://localhost:5000/swagger**

To authenticate in Swagger:
1. Call `POST /api/auth/login` with credentials
2. Copy the `token` from the response
3. Click **Authorize** → enter `Bearer <token>`

---

## Sample User Accounts

| Role | Email | Password |
|------|-------|----------|
| Administrator | admin@raras.com | Admin@1234 |
| Manager | manager@raras.com | Manager@1234 |
| Viewer | viewer@raras.com | Viewer@1234 |

> ⚠️ These are development-only credentials. Change them before deploying to production.

---

## Role & Permission Model

| Permission | Viewer | Manager | Administrator |
|-----------|--------|---------|---------------|
| View assets | ✓ | ✓ | ✓ |
| Create/edit assets | — | ✓ | ✓ |
| Archive assets | — | — | ✓ |
| Assign assets | — | ✓ | ✓ |
| View org units | ✓ | ✓ | ✓ |
| Create/edit org units | — | ✓ | ✓ |
| Move/archive org units | — | — | ✓ |
| Upload documents | — | ✓ | ✓ |
| Delete documents | — | ✓ | ✓ |
| Manage users | — | — | ✓ |
| Manage categories | — | — | ✓ |
| View audit logs | — | — | ✓ |

---

## File Storage Configuration

Documents are stored on the local filesystem by default.

```json
"FileStorage": {
  "LocalPath": "uploads"
}
```

- `LocalPath` can be absolute (`/mnt/storage/uploads`) or relative to the API working directory.
- Files are stored with UUID-based names to prevent conflicts and path traversal attacks.
- Documents are never served as static files — all access goes through the authenticated API endpoint.
- Maximum file size: **20 MB** (configurable in `DocumentService`).
- Allowed types: PDF, JPG, JPEG, PNG, DOC, DOCX, XLS, XLSX.

To swap to cloud storage (S3, Azure Blob), implement `IFileStorageService` and register it in `DependencyInjection.cs`.

---

## Major Design Decisions

### Clean Architecture
Keeps business logic independent of frameworks. Domain entities have no EF or ASP.NET dependencies. The Application layer defines interfaces (`IApplicationDbContext`, `IFileStorageService`, `IJwtService`) that Infrastructure implements — making the core testable in isolation.

### JWT Authentication Strategy
Tokens are stored in `sessionStorage` (frontend) rather than `localStorage` or cookies to balance security and simplicity. Tokens expire in 8 hours. A future improvement is adding refresh tokens or a token revocation list.

### Authorization
Every protected API endpoint has an explicit `[Authorize]` or `[Authorize(Roles="...")]` attribute. The Angular UI hides unauthorized actions, but the API enforces them independently.

### Organization Hierarchy
Stored as an adjacency list (each `OrganizationUnit` has a `ParentId` FK). Circular hierarchy detection uses a BFS traversal of all descendants before allowing a move. This is safe for the expected scale; CTEs or nested sets would be considered for very large hierarchies.

### Asset Numbering
Auto-generated as `AST-YYYYMMDD-NNNNN`. The sequence resets per day but the unique index on `AssetNumber` prevents duplicates. The format is human-readable and stable — it never changes after assignment.

### Asset History
Immutable records are written transactionally with each significant change (create, update, status change, reassignment, document upload/delete). History is not editable through the UI.

### Soft Delete / Archive
No physical deletion for Org Units, Asset Categories, or Assets that would break historical records. `IsActive` / `IsArchived` flags are used instead. Physical deletion is only permitted for documents where authorized.

### File Upload Security
- Extension whitelist validation
- MIME type whitelist validation
- File size limit (20 MB)
- UUID-based stored filenames (path traversal prevention)
- Files never exposed as a static folder

### Database Design
PostgreSQL with EF Core migrations. Indexes are defined on all commonly-queried columns (AssetNumber, SerialNumber, OrgUnit FK, Status, Category FK). Timestamps are UTC.

---

## Known Limitations

- No refresh token implementation (tokens are 8-hour single-use)
- Local file storage only (cloud abstraction is in place but not implemented)
- Organization scope for Managers is not yet enforced (Managers can see all org units)
- No email/password reset flow
- Integration test project is scaffolded but tests require further implementation

---

## Future Improvements

- Add refresh token rotation
- Implement Azure Blob / S3 storage adapter
- Add organizational scope enforcement for Manager role
- Add bulk import/export for assets (CSV/Excel)
- Add email notifications for status changes
- Add asset QR code generation
- Implement full-text search via PostgreSQL tsvector
- Add scheduled jobs for maintenance reminders
