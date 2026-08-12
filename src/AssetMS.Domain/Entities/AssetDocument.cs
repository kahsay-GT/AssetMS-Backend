using AssetMS.Domain.Common;

namespace AssetMS.Domain.Entities;

public class AssetDocument : BaseEntity
{
    public Guid AssetId { get; set; }
    public string OriginalFileName { get; set; } = string.Empty;
    public string StoredFileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string DocumentType { get; set; } = string.Empty;
    public Guid UploadedById { get; set; }
    public string? Description { get; set; }

    // Navigation
    public Asset Asset { get; set; } = null!;
    public ApplicationUser UploadedBy { get; set; } = null!;
}
