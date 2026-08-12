using AssetMS.Domain.Common;

namespace AssetMS.Domain.Entities;

public class AssetCategory : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation
    public ICollection<Asset> Assets { get; set; } = new List<Asset>();
}
