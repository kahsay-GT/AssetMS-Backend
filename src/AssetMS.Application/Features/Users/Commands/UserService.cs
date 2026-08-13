using AssetMS.Application.Common;
using AssetMS.Application.Features.Users.DTOs;
using AssetMS.Application.Interfaces;
using AssetMS.Domain.Entities;
using AssetMS.Domain.Enums;
using AssetMS.Domain.Exceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AssetMS.Application.Features.Users.Commands;

public class UserService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly IAuditService _auditService;
    private readonly ICurrentUserService _currentUser;

    public UserService(
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager,
        IAuditService auditService,
        ICurrentUserService currentUser)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _auditService = auditService;
        _currentUser = currentUser;
    }

    public async Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken ct = default)
    {
        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser != null)
            throw new ConflictException($"A user with email '{request.Email}' already exists.");

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            throw new DomainException(string.Join("; ", result.Errors.Select(e => e.Description)));

        // Assign roles
        foreach (var role in request.Roles)
        {
            if (await _roleManager.RoleExistsAsync(role))
                await _userManager.AddToRoleAsync(user, role);
        }

        await _auditService.LogAsync(AuditAction.UserCreated, "User", user.Id.ToString(),
            newValues: $"{{\"email\":\"{user.Email}\"}}", cancellationToken: ct);

        return await GetByIdAsync(user.Id, ct);
    }

    public async Task<UserDto> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken ct = default)
    {
        var user = await _userManager.FindByIdAsync(id.ToString())
            ?? throw new NotFoundException("User", id);

        var previousEmail = user.Email;
        user.FirstName = request.FirstName;
        user.LastName = request.LastName;
        user.Email = request.Email;
        user.UserName = request.Email;
        user.UpdatedAt = DateTime.UtcNow;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
            throw new DomainException(string.Join("; ", result.Errors.Select(e => e.Description)));

        await _auditService.LogAsync(AuditAction.UserUpdated, "User", id.ToString(),
            previousValues: $"{{\"email\":\"{previousEmail}\"}}",
            newValues: $"{{\"email\":\"{user.Email}\"}}",
            cancellationToken: ct);

        return await GetByIdAsync(id, ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var user = await _userManager.FindByIdAsync(id.ToString())
            ?? throw new NotFoundException("User", id);

        // Prevent deleting yourself
        if (_currentUser.UserId == id)
            throw new DomainException("You cannot delete your own account.");

        // Prevent deleting the last administrator
        var roles = await _userManager.GetRolesAsync(user);
        if (roles.Contains("Administrator"))
        {
            var adminUsers = await _userManager.GetUsersInRoleAsync("Administrator");
            if (adminUsers.Count <= 1)
                throw new DomainException("Cannot delete the last Administrator account.");
        }

        var result = await _userManager.DeleteAsync(user);
        if (!result.Succeeded)
            throw new DomainException(string.Join("; ", result.Errors.Select(e => e.Description)));

        await _auditService.LogAsync(AuditAction.UserDeactivated, "User", id.ToString(),
            previousValues: $"{{\"email\":\"{user.Email}\"}}",
            notes: "User permanently deleted",
            cancellationToken: ct);
    }

    public async Task DeactivateAsync(Guid id, CancellationToken ct = default)
    {
        var user = await _userManager.FindByIdAsync(id.ToString())
            ?? throw new NotFoundException("User", id);

        user.IsActive = false;
        user.UpdatedAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);

        await _auditService.LogAsync(AuditAction.UserDeactivated, "User", id.ToString(), cancellationToken: ct);
    }

    public async Task ReactivateAsync(Guid id, CancellationToken ct = default)
    {
        var user = await _userManager.FindByIdAsync(id.ToString())
            ?? throw new NotFoundException("User", id);

        user.IsActive = true;
        user.UpdatedAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);

        await _auditService.LogAsync(AuditAction.UserReactivated, "User", id.ToString(), cancellationToken: ct);
    }

    public async Task AssignRolesAsync(Guid id, AssignRolesRequest request, CancellationToken ct = default)
    {
        var user = await _userManager.FindByIdAsync(id.ToString())
            ?? throw new NotFoundException("User", id);

        // Prevent removing own admin if last admin
        var isCurrentUser = _currentUser.UserId == id;
        var currentRoles = await _userManager.GetRolesAsync(user);
        
        if (isCurrentUser && currentRoles.Contains("Administrator") && !request.Roles.Contains("Administrator"))
        {
            var adminUsers = await _userManager.GetUsersInRoleAsync("Administrator");
            if (adminUsers.Count <= 1)
                throw new DomainException("Cannot remove the last Administrator role from your own account.");
        }

        await _userManager.RemoveFromRolesAsync(user, currentRoles);
        foreach (var role in request.Roles)
        {
            if (await _roleManager.RoleExistsAsync(role))
                await _userManager.AddToRoleAsync(user, role);
        }

        await _auditService.LogAsync(AuditAction.RoleAssigned, "User", id.ToString(),
            previousValues: string.Join(",", currentRoles),
            newValues: string.Join(",", request.Roles),
            cancellationToken: ct);
    }

    public async Task<UserDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var user = await _userManager.FindByIdAsync(id.ToString())
            ?? throw new NotFoundException("User", id);

        var roles = await _userManager.GetRolesAsync(user);

        return MapToDto(user, roles.ToList());
    }

    public async Task<PagedResult<UserDto>> GetPagedAsync(PaginationParams pagination, CancellationToken ct = default)
    {
        var query = _userManager.Users.AsQueryable();

        if (!string.IsNullOrWhiteSpace(pagination.Search))
        {
            var search = pagination.Search.ToLower();
            query = query.Where(u =>
                u.Email!.ToLower().Contains(search) ||
                u.FirstName.ToLower().Contains(search) ||
                u.LastName.ToLower().Contains(search));
        }

        var totalCount = await query.CountAsync(ct);

        query = pagination.SortBy?.ToLower() switch
        {
            "email" => pagination.SortDescending ? query.OrderByDescending(u => u.Email) : query.OrderBy(u => u.Email),
            "createdat" => pagination.SortDescending ? query.OrderByDescending(u => u.CreatedAt) : query.OrderBy(u => u.CreatedAt),
            _ => pagination.SortDescending ? query.OrderByDescending(u => u.LastName) : query.OrderBy(u => u.LastName)
        };

        var users = await query
            .Skip((pagination.Page - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync(ct);

        var dtos = new List<UserDto>();
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            dtos.Add(MapToDto(user, roles.ToList()));
        }

        return PagedResult<UserDto>.Create(dtos, totalCount, pagination.Page, pagination.PageSize);
    }

    private static UserDto MapToDto(ApplicationUser user, List<string> roles)
        => new()
        {
            Id = user.Id,
            Email = user.Email!,
            FirstName = user.FirstName,
            LastName = user.LastName,
            FullName = user.FullName,
            IsActive = user.IsActive,
            Roles = roles,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        };
}
