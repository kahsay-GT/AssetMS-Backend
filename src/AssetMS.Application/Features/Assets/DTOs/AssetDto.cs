using AssetMS.Domain.Enums;

namespace AssetMS.Application.Features.Assets.DTOs;

public class AssetDto
{
    public Guid Id { get; set; }
    public string AssetNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? SerialNumber { get; set; }
    public string? Manufacturer { get; set; }
    public string? Model { get; set; }
    public DateTime? PurchaseDate { get; set; }
    public decimal? PurchaseCost { get; set; }
    public AssetStatusEnum Status { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public Guid OrganizationUnitId { get; set; }
    public string OrganizationUnitName { get; set; } = string.Empty;
    public string OrganizationUnitPath { get; set; } = string.Empty;
    public bool IsArchived { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class AssetListDto
{
    public Guid Id { get; set; }
    public string AssetNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string? SerialNumber { get; set; }
    public AssetStatusEnum Status { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public string OrganizationUnitName { get; set; } = string.Empty;
    public bool IsArchived { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class CreateAssetRequest
{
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
}

public class UpdateAssetRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid CategoryId { get; set; }
    public string? SerialNumber { get; set; }
    public string? Manufacturer { get; set; }
    public string? Model { get; set; }
    public DateTime? PurchaseDate { get; set; }
    public decimal? PurchaseCost { get; set; }
}

public class ChangeAssetStatusRequest
{
    public AssetStatusEnum NewStatus { get; set; }
    public string? Notes { get; set; }
}

public class AssignAssetRequest
{
    public Guid OrganizationUnitId { get; set; }
    public string? Notes { get; set; }
}

public class AssetFilterParams : AssetMS.Application.Common.PaginationParams
{
    public Guid? CategoryId { get; set; }
    public AssetStatusEnum? Status { get; set; }
    public Guid? OrganizationUnitId { get; set; }
    public bool IncludeArchived { get; set; } = false;
    public string? AssetNumber { get; set; }
    public string? SerialNumber { get; set; }
}
