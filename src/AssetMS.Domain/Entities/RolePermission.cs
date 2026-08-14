namespace AssetMS.Domain.Entities;

/// <summary>
/// Join table linking a role to a permission.
/// </summary>
public class RolePermission
{
    public Guid RoleId { get; set; }
    public Guid PermissionId { get; set; }
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ApplicationRole Role { get; set; } = null!;
    public Permission Permission { get; set; } = null!;
}
