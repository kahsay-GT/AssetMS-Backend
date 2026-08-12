using AssetMS.Application.Interfaces;
using AssetMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AssetMS.Application.Features.Dashboard;

public class DashboardDto
{
    public int TotalAssets { get; set; }
    public int ActiveAssets { get; set; }
    public int UnderMaintenanceAssets { get; set; }
    public int RetiredDisposedAssets { get; set; }
    public int TotalOrganizationUnits { get; set; }
    public int ActiveOrganizationUnits { get; set; }
    public int TotalCategories { get; set; }
    public List<RecentAssetDto> RecentlyAddedAssets { get; set; } = new();
    public List<RecentAssetDto> RecentlyChangedAssets { get; set; } = new();
    public List<AssetStatusSummary> AssetsByStatus { get; set; } = new();
    public List<CategorySummary> AssetsByCategory { get; set; } = new();
}

public class RecentAssetDto
{
    public Guid Id { get; set; }
    public string AssetNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string OrganizationUnit { get; set; } = string.Empty;
    public DateTime Date { get; set; }
}

public class AssetStatusSummary
{
    public string Status { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class CategorySummary
{
    public string Category { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class DashboardService
{
    private readonly IApplicationDbContext _db;

    public DashboardService(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<DashboardDto> GetDashboardAsync(CancellationToken ct = default)
    {
        var activeAssets = await _db.Assets.Where(a => !a.IsArchived).ToListAsync(ct);

        var recentlyAdded = await _db.Assets
            .Include(a => a.OrganizationUnit)
            .Where(a => !a.IsArchived)
            .OrderByDescending(a => a.CreatedAt)
            .Take(5)
            .Select(a => new RecentAssetDto
            {
                Id = a.Id, AssetNumber = a.AssetNumber, Name = a.Name,
                Status = a.Status.ToString(), OrganizationUnit = a.OrganizationUnit.Name, Date = a.CreatedAt
            })
            .ToListAsync(ct);

        var recentlyChanged = await _db.Assets
            .Include(a => a.OrganizationUnit)
            .Where(a => !a.IsArchived)
            .OrderByDescending(a => a.UpdatedAt)
            .Take(5)
            .Select(a => new RecentAssetDto
            {
                Id = a.Id, AssetNumber = a.AssetNumber, Name = a.Name,
                Status = a.Status.ToString(), OrganizationUnit = a.OrganizationUnit.Name, Date = a.UpdatedAt
            })
            .ToListAsync(ct);

        var byStatus = activeAssets
            .GroupBy(a => a.Status)
            .Select(g => new AssetStatusSummary { Status = g.Key.ToString(), Count = g.Count() })
            .ToList();

        var byCategory = await _db.Assets
            .Include(a => a.Category)
            .Where(a => !a.IsArchived)
            .GroupBy(a => a.Category.Name)
            .Select(g => new CategorySummary { Category = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        return new DashboardDto
        {
            TotalAssets = activeAssets.Count,
            ActiveAssets = activeAssets.Count(a => a.Status == AssetStatusEnum.Active || a.Status == AssetStatusEnum.Assigned),
            UnderMaintenanceAssets = activeAssets.Count(a => a.Status == AssetStatusEnum.UnderMaintenance),
            RetiredDisposedAssets = activeAssets.Count(a => a.Status == AssetStatusEnum.Retired || a.Status == AssetStatusEnum.Disposed),
            TotalOrganizationUnits = await _db.OrganizationUnits.CountAsync(ct),
            ActiveOrganizationUnits = await _db.OrganizationUnits.CountAsync(o => o.IsActive, ct),
            TotalCategories = await _db.AssetCategories.CountAsync(c => c.IsActive, ct),
            RecentlyAddedAssets = recentlyAdded,
            RecentlyChangedAssets = recentlyChanged,
            AssetsByStatus = byStatus,
            AssetsByCategory = byCategory
        };
    }
}
