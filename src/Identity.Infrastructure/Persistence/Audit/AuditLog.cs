using System.Net;
using System.Text.Json;
using Identity.Application.Common.Interfaces;

namespace Identity.Infrastructure.Persistence.Audit;

internal sealed class AuditLog(IdentityDbContext db, IRequestContext requestContext, IDateTimeProvider clock) : IAuditLog
{
    public void Record(string eventType, Guid? tenantId, Guid? userId, object? data = null) =>
        db.AuditEvents.Add(new AuditEvent
        {
            OccurredAt = clock.UtcNow,
            TenantId = tenantId,
            UserId = userId,
            ActorId = requestContext.UserId is { } actor && actor != userId ? actor : null,
            EventType = eventType,
            IpAddress = IPAddress.TryParse(requestContext.IpAddress, out var ip) ? ip : null,
            UserAgent = requestContext.UserAgent is { Length: > 512 } ua ? ua[..512] : requestContext.UserAgent,
            Data = data is null ? "{}" : JsonSerializer.Serialize(data),
        });
}
