using Identity.Domain.Permissions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Infrastructure.Persistence.Configurations;

internal sealed class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    private static readonly DateTime SeededAt = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    /// <summary>
    /// The permission catalogue. Ids are fixed so the seed is stable across migrations.
    /// Add new permissions here and create a migration; never reuse or change an existing id.
    /// </summary>
    internal static readonly (Guid Id, string Code, string Description)[] Seed =
    [
        (new("01943d00-0000-7000-8000-000000000001"), "tenant:read", "View tenants"),
        (new("01943d00-0000-7000-8000-000000000002"), "tenant:manage", "Create, update and suspend tenants"),
        (new("01943d00-0000-7000-8000-000000000003"), "user:read", "View users"),
        (new("01943d00-0000-7000-8000-000000000004"), "user:manage", "Create, update, lock and delete users"),
        (new("01943d00-0000-7000-8000-000000000005"), "role:read", "View roles and their permissions"),
        (new("01943d00-0000-7000-8000-000000000006"), "role:manage", "Create roles, change permissions, assign roles"),
        (new("01943d00-0000-7000-8000-000000000007"), "api_client:manage", "Register and rotate API clients"),
        (new("01943d00-0000-7000-8000-000000000008"), "policy:read", "View insurance policies"),
        (new("01943d00-0000-7000-8000-000000000009"), "policy:write", "Create and change insurance policies"),
        (new("01943d00-0000-7000-8000-00000000000a"), "claim:read", "View claims"),
        (new("01943d00-0000-7000-8000-00000000000b"), "claim:approve", "Approve or reject claims"),
    ];

    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.ToTable("permissions");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();

        builder.Property(p => p.Code).HasMaxLength(PermissionCode.MaxLength);
        builder.HasIndex(p => p.Code).IsUnique();

        builder.Property(p => p.Description).HasMaxLength(Permission.DescriptionMaxLength);

        builder.HasData(Seed.Select(p => new
        {
            Id = new PermissionId(p.Id),
            Code = PermissionCode.Create(p.Code),
            p.Description,
            CreatedAt = SeededAt,
            UpdatedAt = SeededAt,
            Version = 1L,
        }));
    }
}
