using AssetMS.Application.Features.Documents.DTOs;
using AssetMS.Application.Interfaces;
using AssetMS.Domain.Entities;
using AssetMS.Domain.Enums;
using AssetMS.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace AssetMS.Application.Features.Documents.Commands;

public class DocumentService
{
    private static readonly string[] AllowedExtensions = { ".pdf", ".jpg", ".jpeg", ".png", ".doc", ".docx", ".xls", ".xlsx" };
    private static readonly string[] AllowedMimeTypes = {
        "application/pdf", "image/jpeg", "image/png",
        "application/msword", "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        "application/vnd.ms-excel", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
    };
    private const long MaxFileSizeBytes = 20 * 1024 * 1024; // 20 MB

    private readonly IApplicationDbContext _db;
    private readonly IFileStorageService _storage;
    private readonly IAuditService _auditService;
    private readonly ICurrentUserService _currentUser;

    public DocumentService(IApplicationDbContext db, IFileStorageService storage, IAuditService auditService, ICurrentUserService currentUser)
    {
        _db = db;
        _storage = storage;
        _auditService = auditService;
        _currentUser = currentUser;
    }

    public async Task<DocumentDto> UploadAsync(UploadDocumentRequest request, CancellationToken ct = default)
    {
        // Validate asset exists
        var asset = await _db.Assets.FirstOrDefaultAsync(a => a.Id == request.AssetId && !a.IsArchived, ct)
            ?? throw new NotFoundException("Asset", request.AssetId);

        // Validate file size
        if (request.FileSize <= 0)
            throw new DomainException("File is empty.");
        if (request.FileSize > MaxFileSizeBytes)
            throw new DomainException($"File size exceeds maximum allowed size of {MaxFileSizeBytes / 1024 / 1024} MB.");

        // Validate extension
        var ext = Path.GetExtension(request.OriginalFileName)?.ToLowerInvariant();
        if (string.IsNullOrEmpty(ext) || !AllowedExtensions.Contains(ext))
            throw new DomainException($"File type '{ext}' is not allowed. Allowed: {string.Join(", ", AllowedExtensions)}");

        // Validate MIME type
        if (!AllowedMimeTypes.Contains(request.ContentType.ToLowerInvariant()))
            throw new DomainException($"Content type '{request.ContentType}' is not allowed.");

        // Generate a safe stored filename
        var storedFileName = $"{Guid.NewGuid()}{ext}";

        await _storage.SaveFileAsync(request.FileStream, storedFileName, request.ContentType, ct);

        var document = new AssetDocument
        {
            AssetId = request.AssetId,
            OriginalFileName = Path.GetFileName(request.OriginalFileName),
            StoredFileName = storedFileName,
            ContentType = request.ContentType,
            FileSize = request.FileSize,
            DocumentType = request.DocumentType,
            UploadedById = _currentUser.UserId!.Value,
            Description = request.Description
        };

        _db.AssetDocuments.Add(document);

        var history = new AssetHistory
        {
            AssetId = request.AssetId,
            Action = AssetHistoryAction.DocumentUploaded,
            NewValue = request.OriginalFileName,
            PerformedById = _currentUser.UserId!.Value
        };
        _db.AssetHistories.Add(history);

        await _db.SaveChangesAsync(ct);

        await _auditService.LogAsync(AuditAction.DocumentUploaded, "AssetDocument", document.Id.ToString(),
            newValues: $"{{\"fileName\":\"{document.OriginalFileName}\",\"assetId\":\"{document.AssetId}\"}}",
            cancellationToken: ct);

        return await GetDocumentDtoAsync(document.Id, ct);
    }

    public async Task DeleteAsync(Guid documentId, CancellationToken ct = default)
    {
        var doc = await _db.AssetDocuments
            .Include(d => d.Asset)
            .FirstOrDefaultAsync(d => d.Id == documentId, ct)
            ?? throw new NotFoundException("AssetDocument", documentId);

        // Delete from storage
        await _storage.DeleteFileAsync(doc.StoredFileName, ct);

        _db.AssetDocuments.Remove(doc);

        var history = new AssetHistory
        {
            AssetId = doc.AssetId,
            Action = AssetHistoryAction.DocumentDeleted,
            PreviousValue = doc.OriginalFileName,
            PerformedById = _currentUser.UserId!.Value
        };
        _db.AssetHistories.Add(history);

        await _db.SaveChangesAsync(ct);

        await _auditService.LogAsync(AuditAction.DocumentDeleted, "AssetDocument", documentId.ToString(),
            cancellationToken: ct);
    }

    public async Task<(Stream Stream, string ContentType, string FileName)> DownloadAsync(Guid documentId, CancellationToken ct = default)
    {
        var doc = await _db.AssetDocuments.FirstOrDefaultAsync(d => d.Id == documentId, ct)
            ?? throw new NotFoundException("AssetDocument", documentId);

        var stream = await _storage.GetFileAsync(doc.StoredFileName, ct);
        return (stream, doc.ContentType, doc.OriginalFileName);
    }

    public async Task<List<DocumentDto>> GetByAssetAsync(Guid assetId, CancellationToken ct = default)
    {
        var docs = await _db.AssetDocuments
            .Include(d => d.UploadedBy)
            .Where(d => d.AssetId == assetId)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync(ct);

        return docs.Select(MapToDto).ToList();
    }

    private async Task<DocumentDto> GetDocumentDtoAsync(Guid id, CancellationToken ct)
    {
        var doc = await _db.AssetDocuments
            .Include(d => d.UploadedBy)
            .FirstOrDefaultAsync(d => d.Id == id, ct)
            ?? throw new NotFoundException("AssetDocument", id);
        return MapToDto(doc);
    }

    private static DocumentDto MapToDto(AssetDocument doc)
        => new()
        {
            Id = doc.Id,
            AssetId = doc.AssetId,
            OriginalFileName = doc.OriginalFileName,
            ContentType = doc.ContentType,
            FileSize = doc.FileSize,
            FileSizeFormatted = FormatFileSize(doc.FileSize),
            DocumentType = doc.DocumentType,
            Description = doc.Description,
            UploadedByName = doc.UploadedBy?.FullName ?? "Unknown",
            UploadedAt = doc.CreatedAt
        };

    private static string FormatFileSize(long bytes)
    {
        if (bytes >= 1024 * 1024) return $"{bytes / (1024.0 * 1024):F1} MB";
        if (bytes >= 1024) return $"{bytes / 1024.0:F1} KB";
        return $"{bytes} B";
    }
}
