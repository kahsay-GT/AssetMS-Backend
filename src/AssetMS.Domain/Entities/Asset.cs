using AssetMS.Domain.Common;
using AssetMS.Domain.Enums;

namespace AssetMS.Domain.Entities;

public class Asset : BaseEntity
{
    public string AssetNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid CategoryId { get; set; }
    public string? SerialNumber { get; set; }
    public string? Manufacturer { get; set; }
    public string? Model { get; set; }
    public DateTime? PurchaseDate { get; set; }
    public decimal? PurchaseCost { get; set; }
    public AssetStatusEnum Status { get; set; } = AssetStatusEnum.Active;
    public Guid OrganizationUnitId { get; set; }
    public bool IsArchived { get; set; } = false;

    // Navigation
    public AssetCategory Category { get; set; } = null!;
    public OrganizationUnit OrganizationUnit { get; set; } = null!;
    public ICollection<AssetDocument> Documents { get; set; } = new List<AssetDocument>();
    public ICollection<AssetHistory> History { get; set; } = new List<AssetHistory>();
}
