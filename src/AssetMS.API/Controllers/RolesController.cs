using AssetMS.Application.Features.Roles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssetMS.API.Controllers;

[ApiController]
[Route("api/roles")]
[Authorize(Roles = "Administrator")]
public class RolesController : ControllerBase
{
    private readonly RoleService _roleService;

    public RolesController(RoleService roleService)
    {
        _roleService = roleService;
    }

    /// <summary>Get all roles with their assigned permissions</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await _roleService.GetAllRolesAsync(ct);
        return Ok(result);
    }

    /// <summary>Get a single role by ID</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _roleService.GetRoleByIdAsync(id, ct);
        return Ok(result);
    }

    /// <summary>Get all permissions grouped by category</summary>
    [HttpGet("permissions")]
    public async Task<IActionResult> GetPermissions(CancellationToken ct)
    {
        var result = await _roleService.GetAllPermissionsGroupedAsync(ct);
        return Ok(result);
    }

    /// <summary>Get all permissions as flat list</summary>
    [HttpGet("permissions/all")]
    public async Task<IActionResult> GetAllPermissions(CancellationToken ct)
    {
        var result = await _roleService.GetAllPermissionsAsync(ct);
        return Ok(result);
    }

    /// <summary>Create a new role with optional permissions</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRoleRequest request, CancellationToken ct)
    {
        var result = await _roleService.CreateRoleAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>Update role description and permissions</summary>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateRoleRequest request, CancellationToken ct)
    {
        var result = await _roleService.UpdateRoleAsync(id, request, ct);
        return Ok(result);
    }

    /// <summary>Delete a role (not allowed for built-in roles)</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _roleService.DeleteRoleAsync(id, ct);
        return NoContent();
    }
}
