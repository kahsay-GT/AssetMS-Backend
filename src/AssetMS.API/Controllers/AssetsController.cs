using AssetMS.Application.Common;
using AssetMS.Application.Features.Assets.Commands;
using AssetMS.Application.Features.Assets.DTOs;
using AssetMS.Application.Features.Documents.Commands;
using AssetMS.Application.Features.Documents.DTOs;
using AssetMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssetMS.API.Controllers;

[ApiController]
[Route("api/assets")]
[Authorize]
public class AssetsController : ControllerBase
{
    private readonly AssetService _assetService;
    private readonly DocumentService _documentService;
    private readonly IApplicationDbContext _db;

    public AssetsController(AssetService assetService, DocumentService documentService, IApplicationDbContext db)
    {
        _assetService = assetService;
        _documentService = documentService;
        _db = db;
    }

    /// <summary>Get paged list of assets with filtering</summary>
    [HttpGet]
    public async Task<ActionResult<PagedResult<AssetListDto>>> GetPaged(
        [FromQuery] AssetFilterParams filter, CancellationToken ct)
    {
        var result = await _assetService.GetPagedAsync(filter, ct);
        return Ok(result);
    }

    /// <summary>Get asset by ID with full details</summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AssetDto>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _assetService.GetByIdAsync(id, ct);
        return Ok(result);
    }

    /// <summary>Create a new asset (Manager/Admin)</summary>
    [HttpPost]
    [Authorize(Roles = "Manager,Administrator")]
    public async Task<ActionResult<AssetDto>> Create([FromBody] CreateAssetRequest request, CancellationToken ct)
    {
        var result = await _assetService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>Update asset details (Manager/Admin)</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Manager,Administrator")]
    public async Task<ActionResult<AssetDto>> Update(Guid id, [FromBody] UpdateAssetRequest request, CancellationToken ct)
    {
        var result = await _assetService.UpdateAsync(id, request, ct);
        return Ok(result);
    }

    /// <summary>Change asset status (Manager/Admin)</summary>
    [HttpPatch("{id:guid}/status")]
    [Authorize(Roles = "Manager,Administrator")]
    public async Task<IActionResult> ChangeStatus(Guid id, [FromBody] ChangeAssetStatusRequest request, CancellationToken ct)
    {
        await _assetService.ChangeStatusAsync(id, request, ct);
        return NoContent();
    }

    /// <summary>Assign asset to an organizational unit (Manager/Admin)</summary>
    [HttpPatch("{id:guid}/assign")]
    [Authorize(Roles = "Manager,Administrator")]
    public async Task<IActionResult> Assign(Guid id, [FromBody] AssignAssetRequest request, CancellationToken ct)
    {
        await _assetService.AssignAsync(id, request, ct);
        return NoContent();
    }

    /// <summary>Archive an asset — soft delete (Admin only)</summary>
    [HttpPatch("{id:guid}/archive")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Archive(Guid id, CancellationToken ct)
    {
        await _assetService.ArchiveAsync(id, ct);
        return NoContent();
    }

    /// <summary>Permanently delete an asset (Admin only)</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _assetService.DeleteAsync(id, ct);
        return NoContent();
    }

    // --- History ---

    /// <summary>Get asset history</summary>
    [HttpGet("{id:guid}/history")]
    public async Task<ActionResult<List<AssetHistoryDto>>> GetHistory(Guid id, CancellationToken ct)
    {
        await _assetService.GetByIdAsync(id, ct); // validate asset exists

        var history = await _db.AssetHistories
            .Include(h => h.PerformedBy)
            .Where(h => h.AssetId == id)
            .OrderByDescending(h => h.Timestamp)
            .Select(h => new AssetHistoryDto
            {
                Id = h.Id,
                Action = h.Action.ToString(),
                PreviousValue = h.PreviousValue,
                NewValue = h.NewValue,
                PerformedBy = h.PerformedBy.FirstName + " " + h.PerformedBy.LastName,
                Timestamp = h.Timestamp,
                Notes = h.Notes
            })
            .ToListAsync(ct);

        return Ok(history);
    }

    // --- Documents ---

    /// <summary>Get all documents for an asset</summary>
    [HttpGet("{id:guid}/documents")]
    public async Task<ActionResult<List<DocumentDto>>> GetDocuments(Guid id, CancellationToken ct)
    {
        var result = await _documentService.GetByAssetAsync(id, ct);
        return Ok(result);
    }

    /// <summary>Upload a document for an asset (Manager/Admin)</summary>
    [HttpPost("{id:guid}/documents")]
    [Authorize(Roles = "Manager,Administrator")]
    [RequestSizeLimit(25 * 1024 * 1024)]
    public async Task<ActionResult<DocumentDto>> UploadDocument(
        Guid id,
        IFormFile file,
        [FromForm] string documentType,
        [FromForm] string? description,
        CancellationToken ct)
    {
        var request = new UploadDocumentRequest
        {
            AssetId = id,
            FileStream = file.OpenReadStream(),
            OriginalFileName = file.FileName,
            ContentType = file.ContentType,
            FileSize = file.Length,
            DocumentType = documentType,
            Description = description
        };

        var result = await _documentService.UploadAsync(request, ct);
        return Ok(result);
    }

    /// <summary>Download a document</summary>
    [HttpGet("{id:guid}/documents/{documentId:guid}/download")]
    public async Task<IActionResult> DownloadDocument(Guid id, Guid documentId, CancellationToken ct)
    {
        var (stream, contentType, fileName) = await _documentService.DownloadAsync(documentId, ct);
        return File(stream, contentType, fileName);
    }

    /// <summary>Delete a document (Manager/Admin)</summary>
    [HttpDelete("{id:guid}/documents/{documentId:guid}")]
    [Authorize(Roles = "Manager,Administrator")]
    public async Task<IActionResult> DeleteDocument(Guid id, Guid documentId, CancellationToken ct)
    {
        await _documentService.DeleteAsync(documentId, ct);
        return NoContent();
    }
}

public class AssetHistoryDto
{
    public Guid Id { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? PreviousValue { get; set; }
    public string? NewValue { get; set; }
    public string PerformedBy { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string? Notes { get; set; }
}
