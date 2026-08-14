using AssetMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AssetMS.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<OrganizationUnit> OrganizationUnits { get; }
    DbSet<Asset> Assets { get; }
    DbSet<AssetCategory> AssetCategories { get; }
    DbSet<AssetDocument> AssetDocuments { get; }
    DbSet<AssetHistory> AssetHistories { get; }
    DbSet<AuditLog> AuditLogs { get; }
    DbSet<Permission> Permissions { get; }
    DbSet<RolePermission> RolePermissions { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
