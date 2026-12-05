using Identity.Domain.ApiClients;
using Identity.Domain.Tenants;
using Identity.Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Infrastructure.Persistence.Configurations;

internal sealed class ApiClientConfiguration : IEntityTypeConfiguration<ApiClient>
{
    public void Configure(EntityTypeBuilder<ApiClient> builder)
    {
        builder.ToTable("api_clients", t =>
            t.HasCheckConstraint("ck_api_clients_status", EnumCheck.In<ApiClientStatus>("status")));

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();

        builder.Property(c => c.ClientId).HasMaxLength(ApiClient.ClientIdMaxLength);
        builder.HasIndex(c => c.ClientId).IsUnique();

        builder.Property(c => c.Name).HasMaxLength(ApiClient.NameMaxLength);
        builder.Property(c => c.SecretHash).HasMaxLength(500);

        // Exposed as IReadOnlyCollection; persisted from the private list as a text[] column.
        builder.Ignore(c => c.Scopes);
        builder.Property<List<string>>("_scopes")
            .HasColumnName("scopes")
            .HasColumnType("text[]");

        builder.HasOne<Tenant>()
            .WithMany()
            .HasForeignKey(c => c.TenantId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
