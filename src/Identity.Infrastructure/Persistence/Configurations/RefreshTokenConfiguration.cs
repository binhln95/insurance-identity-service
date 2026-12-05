using Identity.Domain.Sessions;
using Identity.Domain.Users;
using Identity.Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Infrastructure.Persistence.Configurations;

internal sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("refresh_tokens", t =>
            t.HasCheckConstraint("ck_refresh_tokens_revoked_reason", EnumCheck.In<RevocationReason>("revoked_reason")));

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).ValueGeneratedNever();

        builder.Property(t => t.TokenHash).HasMaxLength(RefreshToken.TokenHashMaxLength);
        builder.HasIndex(t => t.TokenHash).IsUnique();

        builder.HasIndex(t => t.FamilyId);
        builder.HasIndex(t => t.ExpiresAt); // cleanup job

        // "Sign out everywhere" and "list my sessions" only look at live tokens.
        builder.HasIndex(t => t.UserId)
            .HasDatabaseName("ix_refresh_tokens_user_id_active")
            .HasFilter("revoked_at IS NULL");

        builder.Property(t => t.IpAddress).HasMaxLength(RefreshToken.IpAddressMaxLength);
        builder.Property(t => t.UserAgent).HasMaxLength(RefreshToken.UserAgentMaxLength);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<RefreshToken>()
            .WithMany()
            .HasForeignKey(t => t.ReplacedById)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
