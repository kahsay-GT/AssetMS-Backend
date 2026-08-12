using AssetMS.Domain.Common;

namespace AssetMS.Domain.Entities;

public class OrganizationUnit : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? ParentId { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation
    public OrganizationUnit? Parent { get; set; }
    public ICollection<OrganizationUnit> Children { get; set; } = new List<OrganizationUnit>();
    public ICollection<Asset> Assets { get; set; } = new List<Asset>();
}
