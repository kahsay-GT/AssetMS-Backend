# Architecture Decision Record — AssetMS

## 1. Why Clean Architecture

**Decision:** Use Robert C. Martin's Clean Architecture with four layers: Domain, Application, Infrastructure, API.

**Rationale:**
- Business rules in Domain and Application have zero framework dependencies, making them independently testable
- Swapping infrastructure (e.g. switching from PostgreSQL to SQL Server, or from local file storage to S3) requires touching only the Infrastructure project
- Controllers stay thin — a controller method is typically 3–5 lines that delegate to an Application service
- Future features (CQRS with MediatR, background jobs, additional APIs) can be added without restructuring

**Trade-off:** More initial ceremony than a single-project approach. Justified by the scale and maintainability requirements of this system.

---

## 2. Authentication & Token Strategy

**Decision:** ASP.NET Core Identity for user/password management; JWT Bearer tokens for API authentication; `sessionStorage` (not `localStorage` or `HttpOnly` cookies) on the frontend.

**Rationale:**
- Identity provides production-quality password hashing (PBKDF2/ASP.NET Core default) out of the box
- JWT is stateless and works naturally with Angular's HTTP interceptor pattern
- `sessionStorage` is cleared when the browser tab closes, limiting the exposure window compared to `localStorage`. An `HttpOnly` cookie would be slightly more secure against XSS but requires CSRF protection; `sessionStorage` + a short expiry is a reasonable pragmatic choice for an internal tool

**Token lifetime:** 8 hours (configurable via `JwtSettings:ExpiryHours`)

**Future:** Add refresh token rotation and a server-side token revocation list (Redis or DB) for logout propagation.

---

## 3. Authorization Strategy

**Decision:** Role-based authorization using ASP.NET Core `[Authorize(Roles="...")]` attributes. Three roles: Administrator, Manager, Viewer.

**Rationale:**
- Role-based authorization covers 100% of the current requirements
- The Authorization layer is isolated — controllers declare requirements; the underlying claims are validated by the JWT middleware
- Roles map directly to the permission matrix in the SRS without additional indirection

**Extensibility:** The SRS defines permission concepts (e.g. `Assets.Create`, `Documents.Upload`). These can be implemented as Claims-based policies without changing the controllers — just modify the `[Authorize(Policy="...")]` attributes and register policies in `Program.cs`.

---

## 4. Organization Hierarchy Model

**Decision:** Adjacency list — each `OrganizationUnit` row stores a nullable `ParentId` foreign key to another row in the same table.

**Rationale:**
- Simple to understand, query, and migrate
- EF Core navigation properties (`Parent`, `Children`) work naturally with it
- Sufficient for hierarchies of hundreds to low thousands of nodes

**Circular hierarchy prevention:** Before any `move` operation, a BFS traversal walks all descendants of the unit being moved. If the target parent ID appears in any descendant, a `CircularHierarchyException` is thrown and the transaction is rolled back.

**Alternative considered:** PostgreSQL recursive CTEs (`WITH RECURSIVE`) for deeper hierarchies. This would be the approach to adopt if the hierarchy grows beyond ~10,000 nodes.

---

## 5. Asset Data Model

**Key fields:**

| Field | Notes |
|-------|-------|
| `AssetNumber` | Auto-generated `AST-YYYYMMDD-NNNNN`. Unique index. Never changes after creation. |
| `Status` | Integer enum stored in DB. Status transitions validated in `AssetService.ChangeStatusAsync`. |
| `CategoryId` | FK to `asset_categories`. Categories use soft-delete (archive). |
| `OrganizationUnitId` | FK to `organization_units`. Reassignment triggers a history record. |
| `IsArchived` | Soft-delete flag. Archived assets are excluded from default queries. |

---

## 6. Asset History Strategy

**Decision:** Immutable `AssetHistory` records written transactionally alongside every significant change.

**What's recorded:**
- Asset created
- Asset updated (basic fields)
- Organization unit changed (reassignment)
- Status changed
- Document uploaded / deleted
- Asset archived

**Storage:** `asset_history` table. `PerformedById` FK to `users`. `PreviousValue` / `NewValue` store JSON-serialised change summaries.

**Immutability:** No `UPDATE` or `DELETE` endpoint exists for history records. They can only be inserted by application services.

---

## 7. File Storage Strategy

**Decision:** Storage abstraction via `IFileStorageService` with a local filesystem implementation for development.

**Interface:**
```csharp
Task<string> SaveFileAsync(Stream fileStream, string storedFileName, string contentType, CancellationToken ct);
Task<Stream> GetFileAsync(string storedFileName, CancellationToken ct);
Task DeleteFileAsync(string storedFileName, CancellationToken ct);
```

**Local implementation:** Files stored in a configurable directory (default: `uploads/` relative to the API working directory). Files are named with a `Guid + original extension` to prevent naming conflicts and path traversal.

**Security:**
- The `uploads/` directory is NOT exposed as a static folder
- All file access goes through the authenticated `/api/assets/{id}/documents/{docId}/download` endpoint
- Extension whitelist + MIME type whitelist + 20 MB size limit enforced on upload
- `Path.GetFileName()` strips any path components from the original filename

**To add S3 or Azure Blob:** Implement `IFileStorageService`, register in `DependencyInjection.cs`. No other changes needed.

---

## 8. Database Design Summary

```
users               — ASP.NET Identity user table
roles               — ASP.NET Identity role table
user_roles          — M:N join

organization_units  — adjacency list hierarchy
asset_categories    — lookup table with soft-delete
assets              — core asset records
asset_documents     — document metadata (files stored on disk)
asset_history       — immutable change log
audit_logs          — system-wide security/action audit trail
```

**Indexes** are defined on:
- `assets.asset_number` (unique)
- `assets.serial_number`
- `assets.status`, `assets.category_id`, `assets.organization_unit_id`, `assets.is_archived`
- `organization_units.code` (unique), `organization_units.parent_id`, `organization_units.is_active`
- `asset_documents.asset_id`, `asset_documents.stored_file_name` (unique)
- `asset_history.asset_id`, `asset_history.timestamp`
- `audit_logs.timestamp`, `audit_logs.user_id`, `audit_logs.action`

**All timestamps are UTC.**

---

## 9. Soft Delete / Archive Strategy

| Entity | Mechanism | Reason |
|--------|-----------|--------|
| `Asset` | `IsArchived` bool | Preserves history, documents, assignment records |
| `OrganizationUnit` | `IsActive` bool | Cannot hard-delete if assets or history reference it |
| `AssetCategory` | `IsActive` bool | Cannot archive if active assets use it |
| `ApplicationUser` | `IsActive` bool | Preserves audit trail and history attribution |
| `AssetDocument` | Physical delete | Files can be physically removed when authorised; history record is written |

---

## 10. API Design

- RESTful, resource-oriented URLs
- Consistent camelCase JSON property naming
- `PagedResult<T>` wrapper for all paginated responses
- Consistent error shape: `{ "error": "..." }`
- HTTP status codes: 200, 201, 204, 400, 401, 403, 404, 409, 422, 500
- Centralized exception handling via `ExceptionHandlingMiddleware`
- No stack traces in responses in production

---

## 11. Frontend Architecture

Feature-based Angular 18 standalone components:

```
src/app/
├── core/          # Auth service, guards, interceptors, API services, models
├── shared/        # Reusable components (confirm-dialog, status-chip, etc.)
├── features/      # dashboard, organization, assets, users, categories, audit
└── layout/        # Shell with Material sidenav
```

**Key patterns:**
- HTTP calls only in `core/services/` — never directly in components
- `authInterceptor` (functional interceptor) attaches JWT to every request and handles 401 globally
- Route guards (`authGuard`, `roleGuard`) protect all authenticated routes
- `NotificationService` centralizes snackbar feedback
- All dialogs and confirmations use Material Dialog or inline overlay patterns

---

## 12. Security Considerations

- Passwords hashed by ASP.NET Identity (PBKDF2 + SHA512 by default)
- JWT key is a long random string (≥32 chars); configured per environment
- CORS restricted to Angular origin (`http://localhost:4200` in dev)
- File uploads validated by extension + MIME type + size
- No raw SQL queries — all DB access via EF Core parameterized queries
- Sensitive fields (password hashes, tokens) never returned in API responses
- Stack traces not exposed in production error responses
- `Path.GetFileName()` used on all stored filenames to prevent path traversal
- Authorization checked at API layer — frontend role-hiding is UX only

---

## 13. Important Trade-offs

| Trade-off | Decision |
|-----------|----------|
| Simple roles vs. fine-grained claims | Simple roles. Claims can be layered on later without structural changes. |
| Local files vs. cloud storage | Local for dev; abstraction is in place for easy cloud swap. |
| Adjacency list vs. nested sets | Adjacency list. Simpler for CRUD; nested sets only needed at large scale. |
| Stateless JWT vs. session tokens | Stateless JWT. Simpler to scale; refresh tokens are the next step. |
| Manual services vs. CQRS+MediatR | Manual services. Less complexity for the initial version; MediatR can be layered in. |
