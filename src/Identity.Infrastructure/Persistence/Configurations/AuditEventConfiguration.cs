using Identity.Infrastructure.Persistence.Audit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Infrastructure.Persistence.Configurations;

internal sealed class AuditEventConfiguration : IEntityTypeConfiguration<AuditEvent>
{
    public void Configure(EntityTypeBuilder<AuditEvent> builder)
    {
        // EF Core cannot create partitioned tables, so the DDL lives in the migration as raw SQL.
        builder.ToTable("audit_events", t => t.ExcludeFromMigrations());

        builder.HasKey(e => new { e.Id, e.OccurredAt });
        builder.Property(e => e.Id).UseIdentityAlwaysColumn();
        builder.Property(e => e.EventType).HasMaxLength(100);
        builder.Property(e => e.Data).HasColumnType("jsonb");
    }
}
