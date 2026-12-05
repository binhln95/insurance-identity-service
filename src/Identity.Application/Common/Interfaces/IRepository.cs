using Identity.Domain.Common;

namespace Identity.Application.Common.Interfaces;

/// <summary>
/// Generic collection-like access to one aggregate type. Aggregate-specific repositories
/// extend this with the queries their use cases need (e.g. <c>GetByEmailAsync</c>).
/// </summary>
/// <remarks>
/// <see cref="Add"/>, <see cref="Update"/> and <see cref="Remove"/> only stage changes;
/// nothing is written until <see cref="IUnitOfWork.SaveChangesAsync"/> commits them in one transaction
/// (together with the aggregates' domain events). That is why they are not async.
/// </remarks>
public interface IRepository<TAggregate, in TId>
    where TAggregate : AggregateRoot<TId>
    where TId : notnull
{
    /// <summary>Loads the aggregate with its children, or <c>null</c> if it does not exist.</summary>
    Task<TAggregate?> GetByIdAsync(TId id, CancellationToken cancellationToken = default);

    /// <summary>Loads every aggregate of this type. Use only for small, bounded sets.</summary>
    Task<IReadOnlyList<TAggregate>> ListAsync(CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(TId id, CancellationToken cancellationToken = default);

    void Add(TAggregate aggregate);

    /// <summary>
    /// Attaches an aggregate that was not loaded through this unit of work.
    /// Aggregates loaded with <see cref="GetByIdAsync"/> are tracked and need no call.
    /// </summary>
    void Update(TAggregate aggregate);

    void Remove(TAggregate aggregate);
}
