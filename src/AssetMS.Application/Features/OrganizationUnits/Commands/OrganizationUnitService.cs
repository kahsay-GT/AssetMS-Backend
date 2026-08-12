using AssetMS.Application.Common;
using AssetMS.Application.Features.OrganizationUnits.DTOs;
using AssetMS.Application.Interfaces;
using AssetMS.Domain.Entities;
using AssetMS.Domain.Enums;
using AssetMS.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace AssetMS.Application.Features.OrganizationUnits.Commands;

public class OrganizationUnitService
{
    private readonly IApplicationDbContext _db;
    private readonly IAuditService _auditService;

    public OrganizationUnitService(IApplicationDbContext db, IAuditService auditService)
    {
        _db = db;
        _auditService = auditService;
    }

    public async Task<OrganizationUnitDto> CreateAsync(CreateOrganizationUnitRequest request, CancellationToken ct = default)
    {
        // Validate unique code
        var codeExists = await _db.OrganizationUnits.AnyAsync(o => o.Code == request.Code, ct);
        if (codeExists)
            throw new ConflictException($"Organization unit code '{request.Code}' already exists.");

        // Validate parent
        if (request.ParentId.HasValue)
        {
            var parent = await _db.OrganizationUnits.FindAsync(new object[] { request.ParentId.Value }, ct);
            if (parent == null || !parent.IsActive)
                throw new NotFoundException("OrganizationUnit", request.ParentId.Value);
        }

        var unit = new OrganizationUnit
        {
            Name = request.Name,
            Code = request.Code,
            Description = request.Description,
            ParentId = request.ParentId,
            IsActive = true
        };

        _db.OrganizationUnits.Add(unit);
        await _db.SaveChangesAsync(ct);

        await _auditService.LogAsync(AuditAction.OrganizationUnitCreated, "OrganizationUnit", unit.Id.ToString(),
            newValues: $"{{\"name\":\"{unit.Name}\",\"code\":\"{unit.Code}\"}}", cancellationToken: ct);

        return await GetByIdAsync(unit.Id, ct);
    }

    public async Task<OrganizationUnitDto> UpdateAsync(Guid id, UpdateOrganizationUnitRequest request, CancellationToken ct = default)
    {
        var unit = await _db.OrganizationUnits.FindAsync(new object[] { id }, ct)
            ?? throw new NotFoundException("OrganizationUnit", id);

        // Check code uniqueness (exclude self)
        var codeExists = await _db.OrganizationUnits.AnyAsync(o => o.Code == request.Code && o.Id != id, ct);
        if (codeExists)
            throw new ConflictException($"Organization unit code '{request.Code}' already exists.");

        var previousValues = $"{{\"name\":\"{unit.Name}\",\"code\":\"{unit.Code}\"}}";

        unit.Name = request.Name;
        unit.Code = request.Code;
        unit.Description = request.Description;
        unit.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        await _auditService.LogAsync(AuditAction.OrganizationUnitUpdated, "OrganizationUnit", id.ToString(),
            previousValues: previousValues,
            newValues: $"{{\"name\":\"{unit.Name}\",\"code\":\"{unit.Code}\"}}",
            cancellationToken: ct);

        return await GetByIdAsync(id, ct);
    }

    public async Task MoveAsync(Guid id, MoveOrganizationUnitRequest request, CancellationToken ct = default)
    {
        var unit = await _db.OrganizationUnits.FindAsync(new object[] { id }, ct)
            ?? throw new NotFoundException("OrganizationUnit", id);

        if (request.NewParentId == id)
            throw new DomainException("An organizational unit cannot be its own parent.");

        // Validate new parent
        if (request.NewParentId.HasValue)
        {
            var newParent = await _db.OrganizationUnits.FindAsync(new object[] { request.NewParentId.Value }, ct)
                ?? throw new NotFoundException("OrganizationUnit", request.NewParentId.Value);

            if (!newParent.IsActive)
                throw new DomainException("Cannot move to an inactive organizational unit.");

            // Detect circular hierarchy
            await EnsureNotDescendantAsync(id, request.NewParentId.Value, ct);
        }

        var oldParentId = unit.ParentId;
        unit.ParentId = request.NewParentId;
        unit.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        await _auditService.LogAsync(AuditAction.OrganizationUnitMoved, "OrganizationUnit", id.ToString(),
            previousValues: $"{{\"parentId\":\"{oldParentId}\"}}",
            newValues: $"{{\"parentId\":\"{request.NewParentId}\"}}",
            cancellationToken: ct);
    }

    public async Task ArchiveAsync(Guid id, CancellationToken ct = default)
    {
        var unit = await _db.OrganizationUnits.FindAsync(new object[] { id }, ct)
            ?? throw new NotFoundException("OrganizationUnit", id);

        var hasActiveAssets = await _db.Assets.AnyAsync(a => a.OrganizationUnitId == id && !a.IsArchived, ct);
        if (hasActiveAssets)
            throw new DomainException("Cannot archive an organizational unit that has active assets assigned to it.");

        unit.IsActive = false;
        unit.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        await _auditService.LogAsync(AuditAction.OrganizationUnitArchived, "OrganizationUnit", id.ToString(),
            cancellationToken: ct);
    }

    public async Task<OrganizationUnitDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var unit = await _db.OrganizationUnits
            .Include(o => o.Parent)
            .FirstOrDefaultAsync(o => o.Id == id, ct)
            ?? throw new NotFoundException("OrganizationUnit", id);

        var assetCount = await _db.Assets.CountAsync(a => a.OrganizationUnitId == id && !a.IsArchived, ct);

        return MapToDto(unit, assetCount);
    }

    public async Task<List<OrganizationUnitDto>> GetTreeAsync(bool includeInactive, CancellationToken ct = default)
    {
        var query = _db.OrganizationUnits.Include(o => o.Children).AsQueryable();
        if (!includeInactive)
            query = query.Where(o => o.IsActive);

        var all = await query.ToListAsync(ct);
        var roots = all.Where(o => o.ParentId == null).ToList();

        return roots.Select(r => MapToTreeDto(r, all)).ToList();
    }

    public async Task<PagedResult<OrganizationUnitDto>> GetPagedAsync(PaginationParams pagination, bool? isActive, CancellationToken ct = default)
    {
        var query = _db.OrganizationUnits.Include(o => o.Parent).AsQueryable();

        if (isActive.HasValue)
            query = query.Where(o => o.IsActive == isActive.Value);

        if (!string.IsNullOrWhiteSpace(pagination.Search))
        {
            var search = pagination.Search.ToLower();
            query = query.Where(o => o.Name.ToLower().Contains(search) || o.Code.ToLower().Contains(search));
        }

        var totalCount = await query.CountAsync(ct);

        query = pagination.SortBy?.ToLower() switch
        {
            "code" => pagination.SortDescending ? query.OrderByDescending(o => o.Code) : query.OrderBy(o => o.Code),
            "createdat" => pagination.SortDescending ? query.OrderByDescending(o => o.CreatedAt) : query.OrderBy(o => o.CreatedAt),
            _ => pagination.SortDescending ? query.OrderByDescending(o => o.Name) : query.OrderBy(o => o.Name)
        };

        var items = await query
            .Skip((pagination.Page - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync(ct);

        var dtos = items.Select(u => MapToDto(u)).ToList();

        return PagedResult<OrganizationUnitDto>.Create(dtos, totalCount, pagination.Page, pagination.PageSize);
    }

    private async Task EnsureNotDescendantAsync(Guid unitId, Guid targetParentId, CancellationToken ct)
    {
        // BFS to find all descendants of unitId
        var visited = new HashSet<Guid>();
        var queue = new Queue<Guid>();
        queue.Enqueue(unitId);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            var children = await _db.OrganizationUnits
                .Where(o => o.ParentId == current)
                .Select(o => o.Id)
                .ToListAsync(ct);

            foreach (var child in children)
            {
                if (child == targetParentId)
                    throw new CircularHierarchyException();

                if (!visited.Contains(child))
                {
                    visited.Add(child);
                    queue.Enqueue(child);
                }
            }
        }
    }

    private static OrganizationUnitDto MapToDto(OrganizationUnit unit, int assetCount = 0)
        => new()
        {
            Id = unit.Id,
            Name = unit.Name,
            Code = unit.Code,
            Description = unit.Description,
            ParentId = unit.ParentId,
            ParentName = unit.Parent?.Name,
            IsActive = unit.IsActive,
            CreatedAt = unit.CreatedAt,
            UpdatedAt = unit.UpdatedAt,
            AssetCount = assetCount
        };

    private static OrganizationUnitDto MapToTreeDto(OrganizationUnit unit, List<OrganizationUnit> all)
    {
        var dto = MapToDto(unit);
        dto.Children = all
            .Where(c => c.ParentId == unit.Id)
            .Select(c => MapToTreeDto(c, all))
            .ToList();
        return dto;
    }
}
