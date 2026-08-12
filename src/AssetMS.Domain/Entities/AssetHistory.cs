using AssetMS.Domain.Enums;

namespace AssetMS.Domain.Entities;

public class AssetHistory
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid AssetId { get; set; }
    public AssetHistoryAction Action { get; set; }
    public string? PreviousValue { get; set; }
    public string? NewValue { get; set; }
    public Guid PerformedById { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string? Notes { get; set; }

    // Navigation
    public Asset Asset { get; set; } = null!;
    public ApplicationUser PerformedBy { get; set; } = null!;
}
