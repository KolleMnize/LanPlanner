using ErrorOr;

namespace LanPlanner.Application.Interfaces;

public interface IUnitOfWork
{
    /// <summary>
    /// Saves all changes made in the current unit of work. 
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>
    /// The result of the save operation wrapped in an ErrorOr result.
    /// Possible error types: <see cref="ErrorType.Unexpected"/>.
    /// </returns>
    Task<ErrorOr<Success>> SaveChanges(CancellationToken cancellationToken);
}