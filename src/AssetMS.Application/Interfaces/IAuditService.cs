using AssetMS.Domain.Enums;

namespace AssetMS.Application.Interfaces;

public interface IAuditService
{
    Task LogAsync(
        AuditAction action,
        string? entityType = null,
        string? entityId = null,
        string? previousValues = null,
        string? newValues = null,
        string? notes = null,
        CancellationToken cancellationToken = default);
}
