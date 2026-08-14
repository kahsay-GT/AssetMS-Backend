namespace AssetMS.Domain.Enums;

/// <summary>
/// All permission keys used throughout the application.
/// These are seeded into the database on first startup.
/// </summary>
public static class Permissions
{
    // ── Dashboard ────────────────────────────────────────────
    public const string DashboardView = "Dashboard.View";

    // ── Organization ─────────────────────────────────────────
    public const string OrganizationView   = "Organization.View";
    public const string OrganizationCreate = "Organization.Create";
    public const string OrganizationEdit   = "Organization.Edit";
    public const string OrganizationDelete = "Organization.Delete";
    public const string OrganizationMove   = "Organization.Move";

    // ── Assets ───────────────────────────────────────────────
    public const string AssetsView   = "Assets.View";
    public const string AssetsCreate = "Assets.Create";
    public const string AssetsEdit   = "Assets.Edit";
    public const string AssetsDelete = "Assets.Delete";
    public const string AssetsAssign = "Assets.Assign";
    public const string AssetsArchive = "Assets.Archive";
    public const string AssetsChangeStatus = "Assets.ChangeStatus";

    // ── Documents ────────────────────────────────────────────
    public const string DocumentsView   = "Documents.View";
    public const string DocumentsUpload = "Documents.Upload";
    public const string DocumentsDelete = "Documents.Delete";

    // ── Categories ───────────────────────────────────────────
    public const string CategoriesView   = "Categories.View";
    public const string CategoriesCreate = "Categories.Create";
    public const string CategoriesEdit   = "Categories.Edit";
    public const string CategoriesDelete = "Categories.Delete";

    // ── Users ────────────────────────────────────────────────
    public const string UsersView   = "Users.View";
    public const string UsersCreate = "Users.Create";
    public const string UsersEdit   = "Users.Edit";
    public const string UsersDelete = "Users.Delete";
    public const string UsersManageRoles = "Users.ManageRoles";

    // ── Roles & Permissions ───────────────────────────────────
    public const string RolesView   = "Roles.View";
    public const string RolesCreate = "Roles.Create";
    public const string RolesEdit   = "Roles.Edit";
    public const string RolesDelete = "Roles.Delete";
    public const string RolesAssignPermissions = "Roles.AssignPermissions";

    // ── Audit ─────────────────────────────────────────────────
    public const string AuditView = "Audit.View";

    // ── Helpers ──────────────────────────────────────────────
    public static readonly IReadOnlyList<(string Name, string DisplayName, string Category, string Description)> All =
        new List<(string, string, string, string)>
    {
        // Dashboard
        (DashboardView, "View Dashboard", "Dashboard", "Access the main dashboard and statistics"),

        // Organization
        (OrganizationView,   "View Organization",   "Organization", "Browse the organizational hierarchy"),
        (OrganizationCreate, "Create Units",         "Organization", "Create new organizational units"),
        (OrganizationEdit,   "Edit Units",           "Organization", "Edit organizational unit details"),
        (OrganizationDelete, "Archive Units",        "Organization", "Archive organizational units"),
        (OrganizationMove,   "Move Units",           "Organization", "Move units within the hierarchy"),

        // Assets
        (AssetsView,         "View Assets",          "Assets", "Browse and search the asset list"),
        (AssetsCreate,       "Create Assets",        "Assets", "Register new assets in the system"),
        (AssetsEdit,         "Edit Assets",          "Assets", "Modify asset details"),
        (AssetsDelete,       "Delete Assets",        "Assets", "Permanently delete assets"),
        (AssetsArchive,      "Archive Assets",       "Assets", "Archive assets (soft delete)"),
        (AssetsAssign,       "Assign Assets",        "Assets", "Reassign assets to organizational units"),
        (AssetsChangeStatus, "Change Asset Status",  "Assets", "Update the lifecycle status of assets"),

        // Documents
        (DocumentsView,   "View Documents",   "Documents", "View and download asset documents"),
        (DocumentsUpload, "Upload Documents", "Documents", "Upload new documents to assets"),
        (DocumentsDelete, "Delete Documents", "Documents", "Remove documents from assets"),

        // Categories
        (CategoriesView,   "View Categories",   "Categories", "Browse asset categories"),
        (CategoriesCreate, "Create Categories", "Categories", "Add new asset categories"),
        (CategoriesEdit,   "Edit Categories",   "Categories", "Modify category details"),
        (CategoriesDelete, "Delete Categories", "Categories", "Archive or delete categories"),

        // Users
        (UsersView,        "View Users",        "Users", "Browse the user list"),
        (UsersCreate,      "Create Users",      "Users", "Register new user accounts"),
        (UsersEdit,        "Edit Users",        "Users", "Modify user details"),
        (UsersDelete,      "Delete Users",      "Users", "Permanently delete user accounts"),
        (UsersManageRoles, "Manage User Roles", "Users", "Assign and remove roles from users"),

        // Roles
        (RolesView,              "View Roles",              "Roles", "Browse roles and their permissions"),
        (RolesCreate,            "Create Roles",            "Roles", "Create new roles"),
        (RolesEdit,              "Edit Roles",              "Roles", "Modify role details"),
        (RolesDelete,            "Delete Roles",            "Roles", "Delete roles from the system"),
        (RolesAssignPermissions, "Assign Permissions",      "Roles", "Assign or revoke permissions on roles"),

        // Audit
        (AuditView, "View Audit Logs", "Audit", "Access the system audit trail"),
    }.AsReadOnly();
}
