using ErrorOr;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Features.Games.GetGameCatalog;

/// <summary>
/// Represents a query interface for retrieving the game catalog.
/// </summary>
/// <remarks>
/// Implementations of this interface should provide the logic to fetch the game catalog for a given user.
/// </remarks>
/// </summary>
public interface IGameCatalogQuery
{
    /// <summary>
    /// Retrieves the game catalog for the specified user.
    /// </summary>
    /// <param name="actorId">The ID of the user for whom to retrieve the game catalog.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the list of game catalog items for the specified user.</returns>
    Task<ErrorOr<IReadOnlyList<GameCatalogItemDto>>> GetCatalog(UserId actorId, CancellationToken cancellationToken);
}
