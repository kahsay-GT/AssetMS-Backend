using AssetMS.Application.Common;
using AssetMS.Application.Features.OrganizationUnits.Commands;
using AssetMS.Application.Features.OrganizationUnits.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssetMS.API.Controllers;

[ApiController]
[Route("api/organization-units")]
[Authorize]
public class OrganizationUnitsController : ControllerBase
{
    private readonly OrganizationUnitService _service;

    public OrganizationUnitsController(OrganizationUnitService service)
    {
        _service = service;
    }

    /// <summary>Get all organization units as a tree structure</summary>
    [HttpGet("tree")]
    public async Task<ActionResult<List<OrganizationUnitDto>>> GetTree(
        [FromQuery] bool includeInactive = false,
        CancellationToken ct = default)
    {
        var result = await _service.GetTreeAsync(includeInactive, ct);
        return Ok(result);
    }

    /// <summary>Get paged list of organization units</summary>
    [HttpGet]
    public async Task<ActionResult<PagedResult<OrganizationUnitDto>>> GetPaged(
        [FromQuery] PaginationParams pagination,
        [FromQuery] bool? isActive = true,
        CancellationToken ct = default)
    {
        var result = await _service.GetPagedAsync(pagination, isActive, ct);
        return Ok(result);
    }

    /// <summary>Get a single organization unit by ID</summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OrganizationUnitDto>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _service.GetByIdAsync(id, ct);
        return Ok(result);
    }

    /// <summary>Create a new organization unit (Manager/Admin)</summary>
    [HttpPost]
    [Authorize(Roles = "Manager,Administrator")]
    public async Task<ActionResult<OrganizationUnitDto>> Create(
        [FromBody] CreateOrganizationUnitRequest request,
        CancellationToken ct)
    {
        var result = await _service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>Update an organization unit (Manager/Admin)</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Manager,Administrator")]
    public async Task<ActionResult<OrganizationUnitDto>> Update(
        Guid id,
        [FromBody] UpdateOrganizationUnitRequest request,
        CancellationToken ct)
    {
        var result = await _service.UpdateAsync(id, request, ct);
        return Ok(result);
    }

    /// <summary>Move an organization unit to a new parent (Admin only)</summary>
    [HttpPatch("{id:guid}/move")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Move(
        Guid id,
        [FromBody] MoveOrganizationUnitRequest request,
        CancellationToken ct)
    {
        await _service.MoveAsync(id, request, ct);
        return NoContent();
    }

    /// <summary>Archive an organization unit (Admin only)</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Archive(Guid id, CancellationToken ct)
    {
        await _service.ArchiveAsync(id, ct);
        return NoContent();
    }
}
