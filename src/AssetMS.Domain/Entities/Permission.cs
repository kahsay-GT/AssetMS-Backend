namespace AssetMS.Domain.Entities;

/// <summary>
/// A fine-grained permission that can be assigned to roles.
/// Permissions are seeded at startup and managed by administrators.
/// </summary>
public class Permission
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Machine-readable key, e.g. "Assets.Create"</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Human-readable display name, e.g. "Create Assets"</summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>Grouping for the UI, e.g. "Assets", "Users", "Organization"</summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>Short description of what this permission allows</summary>
    public string? Description { get; set; }

    // Navigation
    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}
