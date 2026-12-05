using System.Linq.Expressions;
using Identity.Application.Common.Interfaces;
using Identity.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Persistence.Repositories;

/// <summary>EF Core implementation of <see cref="IRepository{TAggregate, TId}"/>.</summary>
internal abstract class Repository<TAggregate, TId>(IdentityDbContext db) : IRepository<TAggregate, TId>
    where TAggregate : AggregateRoot<TId>
    where TId : notnull
{
    protected IdentityDbContext Db { get; } = db;

    protected DbSet<TAggregate> Set => Db.Set<TAggregate>();

    /// <summary>
    /// Base query used to load whole aggregates. Override to <c>Include</c> child entities,
    /// so every load returns a complete aggregate.
    /// </summary>
    protected virtual IQueryable<TAggregate> Query => Set;

    public virtual Task<TAggregate?> GetByIdAsync(TId id, CancellationToken cancellationToken = default) =>
        Query.FirstOrDefaultAsync(HasId(id), cancellationToken);

    public virtual async Task<IReadOnlyList<TAggregate>> ListAsync(CancellationToken cancellationToken = default) =>
        await Query.ToListAsync(cancellationToken);

    public Task<bool> ExistsAsync(TId id, CancellationToken cancellationToken = default) =>
        Set.AnyAsync(HasId(id), cancellationToken);

    public void Add(TAggregate aggregate) => Set.Add(aggregate);

    public void Update(TAggregate aggregate)
    {
        // Tracked aggregates are already change-detected; calling Update on them would mark
        // every column as modified, so only attach aggregates that are not tracked yet.
        if (Db.Entry(aggregate).State == EntityState.Detached)
        {
            Set.Update(aggregate);
        }
    }

    public void Remove(TAggregate aggregate) => Set.Remove(aggregate);

    /// <summary>
    /// Builds <c>e =&gt; e.Id == id</c>. The generic <typeparamref name="TId"/> has no <c>==</c> in C#,
    /// but the strongly-typed ID records do, and EF translates the call through their value converters.
    /// The id is read from a closure so EF sends it as a SQL parameter rather than inlining it.
    /// </summary>
    protected static Expression<Func<TAggregate, bool>> HasId(TId id)
    {
        Expression<Func<TId>> idValue = () => id;
        var entity = Expression.Parameter(typeof(TAggregate), "e");
        var body = Expression.Equal(Expression.Property(entity, nameof(Entity<TId>.Id)), idValue.Body);
        return Expression.Lambda<Func<TAggregate, bool>>(body, entity);
    }
}
