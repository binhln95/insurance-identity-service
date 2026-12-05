using Identity.Domain.Permissions;
using Identity.Domain.Roles;
using Identity.Domain.Tenants;
using Identity.Infrastructure.Persistence.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Infrastructure.Persistence.Configurations;

internal sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("roles");

        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedNever();

        builder.Property(r => r.Code).HasMaxLength(Role.CodeMaxLength);
        builder.Property(r => r.Name).HasMaxLength(Role.NameMaxLength);
        builder.Property(r => r.Description).HasMaxLength(Role.DescriptionMaxLength);

        // One code per tenant; NULLS NOT DISTINCT makes system role codes (tenant_id NULL) unique too.
        builder.HasIndex(r => new { r.TenantId, r.Code }).IsUnique().AreNullsDistinct(false);

        builder.HasOne<Tenant>()
            .WithMany()
            .HasForeignKey(r => r.TenantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(r => r.Permissions)
            .WithOne()
            .HasForeignKey(rp => rp.RoleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasData(RbacCatalog.Roles.Select(r => new
        {
            Id = new RoleId(r.Id),
            TenantId = (TenantId?)null,
            r.Code,
            r.Name,
            Description = (string?)r.Description,
            IsSystem = true,
            CreatedAt = RbacCatalog.SeededAt,
            UpdatedAt = RbacCatalog.SeededAt,
            Version = 1L,
        }));
    }
}

internal sealed class RolePermissionConfiguration : IEntityTypeConfiguration<RolePermission>
{
    public void Configure(EntityTypeBuilder<RolePermission> builder)
    {
        builder.ToTable("role_permissions");

        builder.HasKey(rp => new { rp.RoleId, rp.PermissionId });

        builder.HasOne<Permission>()
            .WithMany()
            .HasForeignKey(rp => rp.PermissionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(rp => rp.PermissionId);

        builder.HasData(RbacCatalog.RolePermissions().Select(rp => new
        {
            RoleId = new RoleId(rp.RoleId),
            PermissionId = new PermissionId(rp.PermissionId),
        }));
    }
}
