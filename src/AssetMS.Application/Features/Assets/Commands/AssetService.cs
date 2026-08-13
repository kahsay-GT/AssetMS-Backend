using AssetMS.Application.Common;
using AssetMS.Application.Features.Assets.DTOs;
using AssetMS.Application.Interfaces;
using AssetMS.Domain.Entities;
using AssetMS.Domain.Enums;
using AssetMS.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace AssetMS.Application.Features.Assets.Commands;

public class AssetService
{
    private readonly IApplicationDbContext _db;
    private readonly IAuditService _auditService;
    private readonly ICurrentUserService _currentUser;

    public AssetService(IApplicationDbContext db, IAuditService auditService, ICurrentUserService currentUser)
    {
        _db = db;
        _auditService = auditService;
        _currentUser = currentUser;
    }

    public async Task<AssetDto> CreateAsync(CreateAssetRequest request, CancellationToken ct = default)
    {
        // Service-level validation (catches cases where FluentValidation filter isn't present in older binaries)
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new DomainException("Asset name is required.");
        if (request.CategoryId == Guid.Empty)
            throw new DomainException("Category is required.");
        if (request.OrganizationUnitId == Guid.Empty)
            throw new DomainException("Organizational unit is required.");

        // Validate category
        var category = await _db.AssetCategories.FirstOrDefaultAsync(c => c.Id == request.CategoryId && c.IsActive, ct)
            ?? throw new NotFoundException("AssetCategory", request.CategoryId);

        // Validate org unit
        var orgUnit = await _db.OrganizationUnits.FirstOrDefaultAsync(o => o.Id == request.OrganizationUnitId && o.IsActive, ct)
            ?? throw new NotFoundException("OrganizationUnit", request.OrganizationUnitId);

        // Generate asset number
        var assetNumber = await GenerateAssetNumberAsync(ct);

        var asset = new Asset
        {
            AssetNumber = assetNumber,
            Name = request.Name,
            Description = request.Description,
            CategoryId = request.CategoryId,
            SerialNumber = request.SerialNumber,
            Manufacturer = request.Manufacturer,
            Model = request.Model,
            PurchaseDate = request.PurchaseDate,
            PurchaseCost = request.PurchaseCost,
            Status = request.Status,
            OrganizationUnitId = request.OrganizationUnitId
        };

        _db.Assets.Add(asset);

        var history = new AssetHistory
        {
            AssetId = asset.Id,
            Action = AssetHistoryAction.Created,
            NewValue = $"Asset created: {asset.Name}",
            PerformedById = _currentUser.UserId!.Value,
            Notes = "Asset created"
        };
        _db.AssetHistories.Add(history);

        await _db.SaveChangesAsync(ct);

        await _auditService.LogAsync(AuditAction.AssetCreated, "Asset", asset.Id.ToString(),
            newValues: $"{{\"name\":\"{asset.Name}\",\"assetNumber\":\"{asset.AssetNumber}\"}}",
            cancellationToken: ct);

        return await GetByIdAsync(asset.Id, ct);
    }

    public async Task<AssetDto> UpdateAsync(Guid id, UpdateAssetRequest request, CancellationToken ct = default)
    {
        var asset = await _db.Assets.FirstOrDefaultAsync(a => a.Id == id && !a.IsArchived, ct)
            ?? throw new NotFoundException("Asset", id);

        var category = await _db.AssetCategories.FirstOrDefaultAsync(c => c.Id == request.CategoryId && c.IsActive, ct)
            ?? throw new NotFoundException("AssetCategory", request.CategoryId);

        var previousValues = $"{{\"name\":\"{asset.Name}\",\"categoryId\":\"{asset.CategoryId}\"}}";

        asset.Name = request.Name;
        asset.Description = request.Description;
        asset.CategoryId = request.CategoryId;
        asset.SerialNumber = request.SerialNumber;
        asset.Manufacturer = request.Manufacturer;
        asset.Model = request.Model;
        asset.PurchaseDate = request.PurchaseDate;
        asset.PurchaseCost = request.PurchaseCost;
        asset.UpdatedAt = DateTime.UtcNow;

        var history = new AssetHistory
        {
            AssetId = asset.Id,
            Action = AssetHistoryAction.Updated,
            PreviousValue = previousValues,
            NewValue = $"{{\"name\":\"{asset.Name}\",\"categoryId\":\"{asset.CategoryId}\"}}",
            PerformedById = _currentUser.UserId!.Value
        };
        _db.AssetHistories.Add(history);

        await _db.SaveChangesAsync(ct);

        await _auditService.LogAsync(AuditAction.AssetUpdated, "Asset", id.ToString(),
            previousValues: previousValues, cancellationToken: ct);

        return await GetByIdAsync(id, ct);
    }

    public async Task ChangeStatusAsync(Guid id, ChangeAssetStatusRequest request, CancellationToken ct = default)
    {
        var asset = await _db.Assets.FirstOrDefaultAsync(a => a.Id == id && !a.IsArchived, ct)
            ?? throw new NotFoundException("Asset", id);

        var previousStatus = asset.Status;

        // Business rule: Retired/Disposed assets cannot be directly assigned without explicit action
        if ((previousStatus == AssetStatusEnum.Retired || previousStatus == AssetStatusEnum.Disposed)
            && request.NewStatus == AssetStatusEnum.Assigned)
            throw new DomainException("A retired or disposed asset cannot be directly assigned. Change the status to Active first.");

        asset.Status = request.NewStatus;
        asset.UpdatedAt = DateTime.UtcNow;

        var history = new AssetHistory
        {
            AssetId = asset.Id,
            Action = AssetHistoryAction.StatusChanged,
            PreviousValue = previousStatus.ToString(),
            NewValue = request.NewStatus.ToString(),
            PerformedById = _currentUser.UserId!.Value,
            Notes = request.Notes
        };
        _db.AssetHistories.Add(history);

        await _db.SaveChangesAsync(ct);

        await _auditService.LogAsync(AuditAction.AssetStatusChanged, "Asset", id.ToString(),
            previousValues: previousStatus.ToString(), newValues: request.NewStatus.ToString(),
            cancellationToken: ct);
    }

    public async Task AssignAsync(Guid id, AssignAssetRequest request, CancellationToken ct = default)
    {
        var asset = await _db.Assets.FirstOrDefaultAsync(a => a.Id == id && !a.IsArchived, ct)
            ?? throw new NotFoundException("Asset", id);

        var orgUnit = await _db.OrganizationUnits.FirstOrDefaultAsync(o => o.Id == request.OrganizationUnitId && o.IsActive, ct)
            ?? throw new NotFoundException("OrganizationUnit", request.OrganizationUnitId);

        var previousOrgUnit = asset.OrganizationUnitId;

        asset.OrganizationUnitId = request.OrganizationUnitId;
        asset.Status = AssetStatusEnum.Assigned;
        asset.UpdatedAt = DateTime.UtcNow;

        var history = new AssetHistory
        {
            AssetId = asset.Id,
            Action = AssetHistoryAction.OrganizationUnitChanged,
            PreviousValue = previousOrgUnit.ToString(),
            NewValue = request.OrganizationUnitId.ToString(),
            PerformedById = _currentUser.UserId!.Value,
            Notes = request.Notes
        };
        _db.AssetHistories.Add(history);

        await _db.SaveChangesAsync(ct);

        await _auditService.LogAsync(AuditAction.AssetAssigned, "Asset", id.ToString(),
            previousValues: $"{{\"orgUnitId\":\"{previousOrgUnit}\"}}",
            newValues: $"{{\"orgUnitId\":\"{request.OrganizationUnitId}\"}}",
            cancellationToken: ct);
    }

    public async Task ArchiveAsync(Guid id, CancellationToken ct = default)
    {
        var asset = await _db.Assets.FirstOrDefaultAsync(a => a.Id == id && !a.IsArchived, ct)
            ?? throw new NotFoundException("Asset", id);

        asset.IsArchived = true;
        asset.UpdatedAt = DateTime.UtcNow;

        var history = new AssetHistory
        {
            AssetId = asset.Id,
            Action = AssetHistoryAction.Archived,
            PerformedById = _currentUser.UserId!.Value
        };
        _db.AssetHistories.Add(history);

        await _db.SaveChangesAsync(ct);

        await _auditService.LogAsync(AuditAction.AssetArchived, "Asset", id.ToString(), cancellationToken: ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var asset = await _db.Assets
            .Include(a => a.Documents)
            .FirstOrDefaultAsync(a => a.Id == id, ct)
            ?? throw new NotFoundException("Asset", id);

        // Remove all associated documents from storage first
        foreach (var doc in asset.Documents)
        {
            try { await _db.AssetDocuments.FindAsync(new object[] { doc.Id }, ct); }
            catch { /* ignore if already gone */ }
        }

        _db.Assets.Remove(asset);
        await _db.SaveChangesAsync(ct);

        await _auditService.LogAsync(AuditAction.AssetArchived, "Asset", id.ToString(),
            previousValues: $"{{\"name\":\"{asset.Name}\",\"assetNumber\":\"{asset.AssetNumber}\"}}",
            notes: "Asset permanently deleted",
            cancellationToken: ct);
    }

    public async Task<AssetDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var asset = await _db.Assets
            .Include(a => a.Category)
            .Include(a => a.OrganizationUnit)
            .ThenInclude(o => o!.Parent)
            .FirstOrDefaultAsync(a => a.Id == id, ct)
            ?? throw new NotFoundException("Asset", id);

        return MapToDto(asset);
    }

    public async Task<PagedResult<AssetListDto>> GetPagedAsync(AssetFilterParams filter, CancellationToken ct = default)
    {
        var query = _db.Assets
            .Include(a => a.Category)
            .Include(a => a.OrganizationUnit)
            .AsQueryable();

        if (!filter.IncludeArchived)
            query = query.Where(a => !a.IsArchived);

        if (filter.CategoryId.HasValue)
            query = query.Where(a => a.CategoryId == filter.CategoryId.Value);

        if (filter.Status.HasValue)
            query = query.Where(a => a.Status == filter.Status.Value);

        if (filter.OrganizationUnitId.HasValue)
            query = query.Where(a => a.OrganizationUnitId == filter.OrganizationUnitId.Value);

        if (!string.IsNullOrWhiteSpace(filter.AssetNumber))
            query = query.Where(a => a.AssetNumber.ToLower().Contains(filter.AssetNumber.ToLower()));

        if (!string.IsNullOrWhiteSpace(filter.SerialNumber))
            query = query.Where(a => a.SerialNumber != null && a.SerialNumber.ToLower().Contains(filter.SerialNumber.ToLower()));

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.ToLower();
            query = query.Where(a =>
                a.Name.ToLower().Contains(search) ||
                a.AssetNumber.ToLower().Contains(search) ||
                (a.SerialNumber != null && a.SerialNumber.ToLower().Contains(search)));
        }

        var totalCount = await query.CountAsync(ct);

        query = filter.SortBy?.ToLower() switch
        {
            "assetnumber" => filter.SortDescending ? query.OrderByDescending(a => a.AssetNumber) : query.OrderBy(a => a.AssetNumber),
            "status" => filter.SortDescending ? query.OrderByDescending(a => a.Status) : query.OrderBy(a => a.Status),
            "createdat" => filter.SortDescending ? query.OrderByDescending(a => a.CreatedAt) : query.OrderBy(a => a.CreatedAt),
            "updatedat" => filter.SortDescending ? query.OrderByDescending(a => a.UpdatedAt) : query.OrderBy(a => a.UpdatedAt),
            _ => filter.SortDescending ? query.OrderByDescending(a => a.Name) : query.OrderBy(a => a.Name)
        };

        var items = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(ct);

        var dtos = items.Select(MapToListDto).ToList();

        return PagedResult<AssetListDto>.Create(dtos, totalCount, filter.Page, filter.PageSize);
    }

    private async Task<string> GenerateAssetNumberAsync(CancellationToken ct)
    {
        // Format: AST-YYYYMMDD-XXXXX
        var today = DateTime.UtcNow.ToString("yyyyMMdd");
        var prefix = $"AST-{today}-";

        var lastNumber = await _db.Assets
            .Where(a => a.AssetNumber.StartsWith(prefix))
            .OrderByDescending(a => a.AssetNumber)
            .Select(a => a.AssetNumber)
            .FirstOrDefaultAsync(ct);

        int sequence = 1;
        if (lastNumber != null)
        {
            var parts = lastNumber.Split('-');
            if (parts.Length == 3 && int.TryParse(parts[2], out var last))
                sequence = last + 1;
        }

        return $"{prefix}{sequence:D5}";
    }

    private static AssetDto MapToDto(Asset asset)
    {
        var path = BuildOrgPath(asset.OrganizationUnit);
        return new AssetDto
        {
            Id = asset.Id,
            AssetNumber = asset.AssetNumber,
            Name = asset.Name,
            Description = asset.Description,
            CategoryId = asset.CategoryId,
            CategoryName = asset.Category?.Name ?? "",
            SerialNumber = asset.SerialNumber,
            Manufacturer = asset.Manufacturer,
            Model = asset.Model,
            PurchaseDate = asset.PurchaseDate,
            PurchaseCost = asset.PurchaseCost,
            Status = asset.Status,
            StatusName = asset.Status.ToString(),
            OrganizationUnitId = asset.OrganizationUnitId,
            OrganizationUnitName = asset.OrganizationUnit?.Name ?? "",
            OrganizationUnitPath = path,
            IsArchived = asset.IsArchived,
            CreatedAt = asset.CreatedAt,
            UpdatedAt = asset.UpdatedAt
        };
    }

    private static AssetListDto MapToListDto(Asset asset)
        => new()
        {
            Id = asset.Id,
            AssetNumber = asset.AssetNumber,
            Name = asset.Name,
            CategoryName = asset.Category?.Name ?? "",
            SerialNumber = asset.SerialNumber,
            Status = asset.Status,
            StatusName = asset.Status.ToString(),
            OrganizationUnitName = asset.OrganizationUnit?.Name ?? "",
            IsArchived = asset.IsArchived,
            CreatedAt = asset.CreatedAt,
            UpdatedAt = asset.UpdatedAt
        };

    private static string BuildOrgPath(OrganizationUnit? unit)
    {
        if (unit == null) return "";
        var parts = new List<string> { unit.Name };
        var current = unit.Parent;
        while (current != null)
        {
            parts.Insert(0, current.Name);
            current = current.Parent;
        }
        return string.Join(" > ", parts);
    }
}
