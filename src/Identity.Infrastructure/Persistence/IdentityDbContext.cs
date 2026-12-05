using System.Text.Json;
using Identity.Application.Common.Interfaces;
using Identity.Domain.ApiClients;
using Identity.Domain.Common;
using Identity.Domain.Permissions;
using Identity.Domain.Roles;
using Identity.Domain.Sessions;
using Identity.Domain.Tenants;
using Identity.Domain.Users;
using Identity.Domain.VerificationTokens;
using Identity.Infrastructure.Persistence.Audit;
using Identity.Infrastructure.Persistence.Converters;
using Identity.Infrastructure.Persistence.Outbox;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Persistence;

public sealed class IdentityDbContext(DbContextOptions<IdentityDbContext> options, IDateTimeProvider dateTimeProvider)
    : DbContext(options), IUnitOfWork
{
    public const string Schema = "identity";

    // Shadow properties added to every aggregate root: kept out of the domain model.
    public const string CreatedAt = nameof(CreatedAt);
    public const string UpdatedAt = nameof(UpdatedAt);
    public const string Version = nameof(Version);

    public DbSet<Tenant> Tenants => Set<Tenant>();

    public DbSet<User> Users => Set<User>();

    public DbSet<Role> Roles => Set<Role>();

    public DbSet<Permission> Permissions => Set<Permission>();

    public DbSet<ApiClient> ApiClients => Set<ApiClient>();

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    public DbSet<VerificationToken> VerificationTokens => Set<VerificationToken>();

    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var utcNow = dateTimeProvider.UtcNow;

        ChangeTracker.DetectChanges();
        StampChangedAggregates(utcNow);
        MoveDomainEventsToOutbox();

        return await base.SaveChangesAsync(cancellationToken);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<TenantId>().HaveConversion<TenantIdConverter>();
        configurationBuilder.Properties<UserId>().HaveConversion<UserIdConverter>();
        configurationBuilder.Properties<RoleId>().HaveConversion<RoleIdConverter>();
        configurationBuilder.Properties<PermissionId>().HaveConversion<PermissionIdConverter>();
        configurationBuilder.Properties<ApiClientId>().HaveConversion<ApiClientIdConverter>();
        configurationBuilder.Properties<RefreshTokenId>().HaveConversion<RefreshTokenIdConverter>();
        configurationBuilder.Properties<VerificationTokenId>().HaveConversion<VerificationTokenIdConverter>();

        configurationBuilder.Properties<Email>().HaveConversion<EmailConverter>().HaveColumnType("citext");
        configurationBuilder.Properties<TenantCode>().HaveConversion<TenantCodeConverter>();
        configurationBuilder.Properties<PermissionCode>().HaveConversion<PermissionCodeConverter>();

        configurationBuilder.Properties<TenantType>().HaveConversion<SnakeCaseEnumConverter<TenantType>>().HaveMaxLength(20);
        configurationBuilder.Properties<TenantStatus>().HaveConversion<SnakeCaseEnumConverter<TenantStatus>>().HaveMaxLength(20);
        configurationBuilder.Properties<UserType>().HaveConversion<SnakeCaseEnumConverter<UserType>>().HaveMaxLength(20);
        configurationBuilder.Properties<UserStatus>().HaveConversion<SnakeCaseEnumConverter<UserStatus>>().HaveMaxLength(20);
        configurationBuilder.Properties<ApiClientStatus>().HaveConversion<SnakeCaseEnumConverter<ApiClientStatus>>().HaveMaxLength(20);
        configurationBuilder.Properties<RevocationReason>().HaveConversion<SnakeCaseEnumConverter<RevocationReason>>().HaveMaxLength(30);
        configurationBuilder.Properties<VerificationPurpose>().HaveConversion<SnakeCaseEnumConverter<VerificationPurpose>>().HaveMaxLength(30);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.HasPostgresExtension("citext");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(IdentityDbContext).Assembly);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes()
                     .Where(t => typeof(IAggregateRoot).IsAssignableFrom(t.ClrType))
                     .ToList())
        {
            var entity = modelBuilder.Entity(entityType.ClrType);
            entity.Ignore(nameof(IAggregateRoot.DomainEvents));
            entity.Property<DateTime>(CreatedAt);
            entity.Property<DateTime>(UpdatedAt);
            entity.Property<long>(Version).IsConcurrencyToken();
        }
    }

    /// <summary>
    /// Sets created/updated timestamps and bumps <c>version</c> for every aggregate that changed,
    /// including aggregates where only a child row changed (e.g. a role assigned to a user).
    /// The version is the optimistic-concurrency token for the whole aggregate.
    /// </summary>
    private void StampChangedAggregates(DateTime utcNow)
    {
        var changedRoots = new HashSet<object>(ReferenceEqualityComparer.Instance);

        foreach (var entry in ChangeTracker.Entries().ToList())
        {
            if (entry.State is EntityState.Unchanged or EntityState.Detached)
            {
                continue;
            }

            if (entry.Entity is IAggregateRoot)
            {
                changedRoots.Add(entry.Entity);
                continue;
            }

            // A child changed: find the aggregate root that owns it through a navigation (User.Roles, Role.Permissions).
            foreach (var foreignKey in entry.Metadata.GetForeignKeys())
            {
                if (foreignKey.PrincipalToDependent is null
                    || !typeof(IAggregateRoot).IsAssignableFrom(foreignKey.PrincipalEntityType.ClrType))
                {
                    continue;
                }

                var keyValues = foreignKey.Properties
                    .Select(p => entry.State == EntityState.Deleted
                        ? entry.Property(p.Name).OriginalValue
                        : entry.Property(p.Name).CurrentValue)
                    .ToArray();

                var owner = ChangeTracker.Entries()
                    .FirstOrDefault(e => e.Metadata == foreignKey.PrincipalEntityType
                                         && foreignKey.PrincipalKey.Properties
                                             .Select(p => e.Property(p.Name).CurrentValue)
                                             .SequenceEqual(keyValues));

                if (owner is not null)
                {
                    changedRoots.Add(owner.Entity);
                }
            }
        }

        foreach (var root in changedRoots)
        {
            var entry = Entry(root);
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Property(CreatedAt).CurrentValue = utcNow;
                    entry.Property(UpdatedAt).CurrentValue = utcNow;
                    entry.Property(Version).CurrentValue = 1L;
                    break;

                case EntityState.Modified or EntityState.Unchanged:
                    entry.Property(UpdatedAt).CurrentValue = utcNow;
                    entry.Property(Version).CurrentValue = (long)entry.Property(Version).OriginalValue! + 1;
                    break;
            }
        }
    }

    /// <summary>Transactional outbox: events are stored in the same transaction as the state change.</summary>
    private void MoveDomainEventsToOutbox()
    {
        var aggregates = ChangeTracker.Entries<IAggregateRoot>()
            .Select(e => e.Entity)
            .Where(a => a.DomainEvents.Count > 0)
            .ToList();

        foreach (var aggregate in aggregates)
        {
            foreach (var domainEvent in aggregate.DomainEvents)
            {
                OutboxMessages.Add(new OutboxMessage
                {
                    Id = domainEvent.EventId,
                    Type = domainEvent.GetType().FullName!,
                    Payload = JsonSerializer.Serialize(domainEvent, domainEvent.GetType()),
                    OccurredAt = domainEvent.OccurredOnUtc,
                });
            }

            aggregate.ClearDomainEvents();
        }
    }
}
