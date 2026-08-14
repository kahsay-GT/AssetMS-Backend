using Microsoft.AspNetCore.Identity;

namespace AssetMS.Domain.Entities;

public class ApplicationRole : IdentityRole<Guid>
{
    public string? Description { get; set; }

    // Navigation
    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();

    public ApplicationRole() { }
    public ApplicationRole(string name) : base(name) { }
}
