using AssetMS.Application.Common;
using AssetMS.Application.Interfaces;
using AssetMS.Domain.Entities;
using AssetMS.Domain.Enums;
using AssetMS.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace AssetMS.Application.Features.Categories.Commands;

public class CategoryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public int AssetCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class CreateCategoryRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class UpdateCategoryRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class CategoryService
{
    private readonly IApplicationDbContext _db;
    private readonly IAuditService _auditService;

    public CategoryService(IApplicationDbContext db, IAuditService auditService)
    {
        _db = db;
        _auditService = auditService;
    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryRequest request, CancellationToken ct = default)
    {
        var exists = await _db.AssetCategories.AnyAsync(c => c.Name.ToLower() == request.Name.ToLower(), ct);
        if (exists) throw new ConflictException($"Category '{request.Name}' already exists.");

        var category = new AssetCategory
        {
            Name = request.Name,
            Description = request.Description,
            IsActive = true
        };
        _db.AssetCategories.Add(category);
        await _db.SaveChangesAsync(ct);

        await _auditService.LogAsync(AuditAction.CategoryCreated, "AssetCategory", category.Id.ToString(),
            newValues: $"{{\"name\":\"{category.Name}\"}}", cancellationToken: ct);

        return await GetByIdAsync(category.Id, ct);
    }

    public async Task<CategoryDto> UpdateAsync(Guid id, UpdateCategoryRequest request, CancellationToken ct = default)
    {
        var category = await _db.AssetCategories.FindAsync(new object[] { id }, ct)
            ?? throw new NotFoundException("AssetCategory", id);

        var exists = await _db.AssetCategories.AnyAsync(c => c.Name.ToLower() == request.Name.ToLower() && c.Id != id, ct);
        if (exists) throw new ConflictException($"Category '{request.Name}' already exists.");

        category.Name = request.Name;
        category.Description = request.Description;
        category.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        await _auditService.LogAsync(AuditAction.CategoryUpdated, "AssetCategory", id.ToString(), cancellationToken: ct);

        return await GetByIdAsync(id, ct);
    }

    public async Task ArchiveAsync(Guid id, CancellationToken ct = default)
    {
        var category = await _db.AssetCategories.FindAsync(new object[] { id }, ct)
            ?? throw new NotFoundException("AssetCategory", id);

        var hasAssets = await _db.Assets.AnyAsync(a => a.CategoryId == id && !a.IsArchived, ct);
        if (hasAssets)
            throw new DomainException("Cannot archive a category that has active assets assigned to it.");

        category.IsActive = false;
        category.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        await _auditService.LogAsync(AuditAction.CategoryArchived, "AssetCategory", id.ToString(), cancellationToken: ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var category = await _db.AssetCategories.FindAsync(new object[] { id }, ct)
            ?? throw new NotFoundException("AssetCategory", id);

        // Cannot delete if any assets (including archived) still reference this category
        var hasAnyAssets = await _db.Assets.AnyAsync(a => a.CategoryId == id, ct);
        if (hasAnyAssets)
            throw new DomainException("Cannot delete a category that has assets assigned to it. Delete or reassign all assets first.");

        _db.AssetCategories.Remove(category);
        await _db.SaveChangesAsync(ct);

        await _auditService.LogAsync(AuditAction.CategoryArchived, "AssetCategory", id.ToString(),
            previousValues: $"{{\"name\":\"{category.Name}\"}}",
            notes: "Category permanently deleted",
            cancellationToken: ct);
    }

    public async Task<CategoryDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var c = await _db.AssetCategories.FindAsync(new object[] { id }, ct)
            ?? throw new NotFoundException("AssetCategory", id);
        var count = await _db.Assets.CountAsync(a => a.CategoryId == id && !a.IsArchived, ct);
        return MapToDto(c, count);
    }

    public async Task<PagedResult<CategoryDto>> GetPagedAsync(PaginationParams pagination, bool? isActive, CancellationToken ct = default)
    {
        var query = _db.AssetCategories.AsQueryable();
        if (isActive.HasValue) query = query.Where(c => c.IsActive == isActive.Value);
        if (!string.IsNullOrWhiteSpace(pagination.Search))
            query = query.Where(c => c.Name.ToLower().Contains(pagination.Search.ToLower()));

        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(c => c.Name)
            .Skip((pagination.Page - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync(ct);

        var dtos = new List<CategoryDto>();
        foreach (var item in items)
        {
            var count = await _db.Assets.CountAsync(a => a.CategoryId == item.Id && !a.IsArchived, ct);
            dtos.Add(MapToDto(item, count));
        }

        return PagedResult<CategoryDto>.Create(dtos, total, pagination.Page, pagination.PageSize);
    }

    public async Task<List<CategoryDto>> GetAllActiveAsync(CancellationToken ct = default)
    {
        var items = await _db.AssetCategories.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync(ct);
        return items.Select(c => MapToDto(c, 0)).ToList();
    }

    private static CategoryDto MapToDto(AssetCategory c, int count)
        => new() { Id = c.Id, Name = c.Name, Description = c.Description, IsActive = c.IsActive, AssetCount = count, CreatedAt = c.CreatedAt, UpdatedAt = c.UpdatedAt };
}
