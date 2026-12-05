using Identity.Domain.Permissions;
using Identity.Infrastructure.Persistence.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Infrastructure.Persistence.Configurations;

internal sealed class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.ToTable("permissions");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();

        builder.Property(p => p.Code).HasMaxLength(PermissionCode.MaxLength);
        builder.HasIndex(p => p.Code).IsUnique();

        builder.Property(p => p.Description).HasMaxLength(Permission.DescriptionMaxLength);

        builder.HasData(RbacCatalog.Permissions.Select(p => new
        {
            Id = new PermissionId(p.Id),
            Code = PermissionCode.Create(p.Code),
            p.Description,
            CreatedAt = RbacCatalog.SeededAt,
            UpdatedAt = RbacCatalog.SeededAt,
            Version = 1L,
        }));
    }
}
