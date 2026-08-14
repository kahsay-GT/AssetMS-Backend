using AssetMS.Application.Interfaces;
using AssetMS.Domain.Entities;
using AssetMS.Domain.Enums;
using AssetMS.Domain.Exceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AssetMS.Application.Features.Roles;

// ── DTOs ──────────────────────────────────────────────────────────────────────

public class PermissionDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class PermissionGroupDto
{
    public string Category { get; set; } = string.Empty;
    public List<PermissionDto> Permissions { get; set; } = new();
}

public class RoleDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int UserCount { get; set; }
    public List<string> Permissions { get; set; } = new();
    public List<Guid> PermissionIds { get; set; } = new();
}

public class CreateRoleRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public List<Guid> PermissionIds { get; set; } = new();
}

public class UpdateRoleRequest
{
    public string? Description { get; set; }
    public List<Guid> PermissionIds { get; set; } = new();
}

// ── Service ───────────────────────────────────────────────────────────────────

public class RoleService
{
    private readonly IApplicationDbContext _db;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IAuditService _auditService;

    public RoleService(
        IApplicationDbContext db,
        RoleManager<ApplicationRole> roleManager,
        UserManager<ApplicationUser> userManager,
        IAuditService auditService)
    {
        _db = db;
        _roleManager = roleManager;
        _userManager = userManager;
        _auditService = auditService;
    }

    // ── Permissions ────────────────────────────────────────────────────────────

    public async Task<List<PermissionGroupDto>> GetAllPermissionsGroupedAsync(CancellationToken ct = default)
    {
        var permissions = await _db.Permissions
            .OrderBy(p => p.Category).ThenBy(p => p.DisplayName)
            .ToListAsync(ct);

        return permissions
            .GroupBy(p => p.Category)
            .Select(g => new PermissionGroupDto
            {
                Category = g.Key,
                Permissions = g.Select(MapPermission).ToList()
            })
            .ToList();
    }

    public async Task<List<PermissionDto>> GetAllPermissionsAsync(CancellationToken ct = default)
    {
        return await _db.Permissions
            .OrderBy(p => p.Category).ThenBy(p => p.DisplayName)
            .Select(p => new PermissionDto
            {
                Id = p.Id, Name = p.Name, DisplayName = p.DisplayName,
                Category = p.Category, Description = p.Description
            })
            .ToListAsync(ct);
    }

    // ── Roles ──────────────────────────────────────────────────────────────────

    public async Task<List<RoleDto>> GetAllRolesAsync(CancellationToken ct = default)
    {
        var roles = await _roleManager.Roles.ToListAsync(ct);
        var result = new List<RoleDto>();

        foreach (var role in roles.OrderBy(r => r.Name))
        {
            var users = await _userManager.GetUsersInRoleAsync(role.Name!);
            var permIds = await _db.RolePermissions
                .Where(rp => rp.RoleId == role.Id)
                .Include(rp => rp.Permission)
                .ToListAsync(ct);

            result.Add(new RoleDto
            {
                Id = role.Id,
                Name = role.Name!,
                Description = role.Description,
                UserCount = users.Count,
                Permissions = permIds.Select(rp => rp.Permission.Name).ToList(),
                PermissionIds = permIds.Select(rp => rp.PermissionId).ToList()
            });
        }

        return result;
    }

    public async Task<RoleDto> GetRoleByIdAsync(Guid id, CancellationToken ct = default)
    {
        var role = await _roleManager.FindByIdAsync(id.ToString())
            ?? throw new NotFoundException("Role", id);

        var users = await _userManager.GetUsersInRoleAsync(role.Name!);
        var permIds = await _db.RolePermissions
            .Where(rp => rp.RoleId == id)
            .Include(rp => rp.Permission)
            .ToListAsync(ct);

        return new RoleDto
        {
            Id = role.Id,
            Name = role.Name!,
            Description = role.Description,
            UserCount = users.Count,
            Permissions = permIds.Select(rp => rp.Permission.Name).ToList(),
            PermissionIds = permIds.Select(rp => rp.PermissionId).ToList()
        };
    }

    public async Task<RoleDto> CreateRoleAsync(CreateRoleRequest request, CancellationToken ct = default)
    {
        if (await _roleManager.RoleExistsAsync(request.Name))
            throw new ConflictException($"Role '{request.Name}' already exists.");

        var role = new ApplicationRole(request.Name) { Description = request.Description };
        var result = await _roleManager.CreateAsync(role);

        if (!result.Succeeded)
            throw new DomainException(string.Join("; ", result.Errors.Select(e => e.Description)));

        // Assign permissions
        await AssignPermissionsAsync(role.Id, request.PermissionIds, ct);

        await _auditService.LogAsync(AuditAction.RoleAssigned, "Role", role.Id.ToString(),
            newValues: $"{{\"name\":\"{role.Name}\"}}", cancellationToken: ct);

        return await GetRoleByIdAsync(role.Id, ct);
    }

    public async Task<RoleDto> UpdateRoleAsync(Guid id, UpdateRoleRequest request, CancellationToken ct = default)
    {
        var role = await _roleManager.FindByIdAsync(id.ToString())
            ?? throw new NotFoundException("Role", id);

        // Protect system roles from description change
        role.Description = request.Description;
        await _roleManager.UpdateAsync(role);

        // Replace permissions
        var existing = _db.RolePermissions.Where(rp => rp.RoleId == id);
        _db.RolePermissions.RemoveRange(existing);
        await _db.SaveChangesAsync(ct);

        await AssignPermissionsAsync(id, request.PermissionIds, ct);

        await _auditService.LogAsync(AuditAction.RoleAssigned, "Role", id.ToString(),
            newValues: $"{{\"permissions\":{request.PermissionIds.Count}}}", cancellationToken: ct);

        return await GetRoleByIdAsync(id, ct);
    }

    public async Task DeleteRoleAsync(Guid id, CancellationToken ct = default)
    {
        var role = await _roleManager.FindByIdAsync(id.ToString())
            ?? throw new NotFoundException("Role", id);

        // Protect built-in roles
        if (new[] { "Administrator", "Manager", "Viewer" }.Contains(role.Name))
            throw new DomainException($"Cannot delete the built-in role '{role.Name}'.");

        var users = await _userManager.GetUsersInRoleAsync(role.Name!);
        if (users.Any())
            throw new DomainException($"Cannot delete role '{role.Name}' while {users.Count} user(s) are assigned to it.");

        var result = await _roleManager.DeleteAsync(role);
        if (!result.Succeeded)
            throw new DomainException(string.Join("; ", result.Errors.Select(e => e.Description)));

        await _auditService.LogAsync(AuditAction.RoleRemoved, "Role", id.ToString(), cancellationToken: ct);
    }

    // ── Private ────────────────────────────────────────────────────────────────

    private async Task AssignPermissionsAsync(Guid roleId, List<Guid> permissionIds, CancellationToken ct)
    {
        if (!permissionIds.Any()) return;

        var validIds = await _db.Permissions
            .Where(p => permissionIds.Contains(p.Id))
            .Select(p => p.Id)
            .ToListAsync(ct);

        var rolePerms = validIds.Select(pid => new RolePermission
        {
            RoleId = roleId,
            PermissionId = pid,
            AssignedAt = DateTime.UtcNow
        }).ToList();

        await _db.RolePermissions.AddRangeAsync(rolePerms, ct);
        await _db.SaveChangesAsync(ct);
    }

    private static PermissionDto MapPermission(Permission p) => new()
    {
        Id = p.Id, Name = p.Name, DisplayName = p.DisplayName,
        Category = p.Category, Description = p.Description
    };
}
