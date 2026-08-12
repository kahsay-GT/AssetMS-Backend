using AssetMS.Application.Interfaces;
using AssetMS.Domain.Entities;
using AssetMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AssetMS.Infrastructure.Services;

public class AuditService : IAuditService
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public AuditService(IApplicationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task LogAsync(
        AuditAction action,
        string? entityType = null,
        string? entityId = null,
        string? previousValues = null,
        string? newValues = null,
        string? notes = null,
        CancellationToken cancellationToken = default)
    {
        var log = new AuditLog
        {
            UserId = _currentUser.UserId,
            UserName = _currentUser.UserName,
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            PreviousValues = previousValues,
            NewValues = newValues,
            Notes = notes,
            Timestamp = DateTime.UtcNow
        };

        _db.AuditLogs.Add(log);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
