using ErrorOr;

namespace LanPlanner.Domain.SharedKernel;

/// <summary>
/// Represents a generic repository interface for CRUD operations on aggregates.
/// </summary>
/// <typeparam name="TAggregate">The type of the entity.</typeparam>
/// <typeparam name="TId">The type of the aggregate's identifier.</typeparam>
public interface IBaseRepository<TAggregate, TId> where TAggregate : Aggregate<TId> where TId : AggregateId
{
    /// <summary>
    /// Creates a new aggregate in the repository.
    /// </summary>
    /// <param name="aggregate">The aggregate to create in the repository.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>
    /// A success result wrapped in an ErrorOr result.
    /// Possible error types: <see cref="ErrorType.Unexpected"/>.
    /// </returns>
    /// <exception cref="OperationCanceledException">Thrown if the operation is canceled.</exception>
    public Task<ErrorOr<Success>> Create(TAggregate aggregate, CancellationToken cancellationToken);

    /// <summary>
    /// Retrieves an aggregate by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the entity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>
    /// The aggregate wrapped in an ErrorOr result.
    /// Possible error types: <see cref="ErrorType.NotFound"/> and <see cref="ErrorType.Unexpected"/>.
    /// </returns>
    /// <exception cref="OperationCanceledException">Thrown if the operation is canceled.</exception>
    public Task<ErrorOr<TAggregate>> GetById(TId id, CancellationToken cancellationToken);

    /// <summary>
    /// Tags an aggregate for removal from the repository.
    /// </summary>
    /// <param name="aggregate">The aggregate to remove from the repository.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>
    /// A success result wrapped in an ErrorOr result.
    /// Possible error types: <see cref="ErrorType.Unexpected"/>.
    /// </returns>
    /// <exception cref="OperationCanceledException">Thrown if the operation is canceled.</exception>
    public Task<ErrorOr<Success>> Remove(TAggregate aggregate, CancellationToken cancellationToken);
}