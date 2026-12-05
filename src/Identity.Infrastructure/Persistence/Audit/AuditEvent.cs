using System.Net;

namespace Identity.Infrastructure.Persistence.Audit;

/// <summary>
/// Append-only security history (logins, password changes, role grants...).
/// Not a domain aggregate: it records what happened, it does not enforce rules.
/// The table is partitioned by month on <see cref="OccurredAt"/> and created with raw SQL in the migration.
/// User ids are not foreign keys, so history outlives deleted users.
/// </summary>
public sealed class AuditEvent
{
    public long Id { get; init; }

    public DateTime OccurredAt { get; init; }

    public Guid? TenantId { get; init; }

    /// <summary>The user the event is about.</summary>
    public Guid? UserId { get; init; }

    /// <summary>Who performed the action, when different from the subject (e.g. an administrator).</summary>
    public Guid? ActorId { get; init; }

    public string EventType { get; init; } = null!;

    public IPAddress? IpAddress { get; init; }

    public string? UserAgent { get; init; }

    public string? CorrelationId { get; init; }

    /// <summary>Event details as JSON. Never contains secrets or token values.</summary>
    public string Data { get; init; } = "{}";
}
