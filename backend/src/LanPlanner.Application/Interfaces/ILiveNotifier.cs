using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties;

namespace LanPlanner.Application.Interfaces;

/// <summary>
/// Provides methods to notify about live changes in the application, such as updates to LAN parties or game catalog.
/// </summary>
public interface ILiveNotifier
{
    /// <summary>
    /// Notifies that a LAN party has changed.
    /// </summary>
    /// <param name="lanPartyId">The ID of the LAN party that changed.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task LanPartyChanged(LanPartyId lanPartyId, CancellationToken ct);
    /// <summary>
    /// Notifies that the game catalog has changed.
    /// </summary>
    /// <param name="gameId">The ID of the game that changed.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task CatalogChanged(GameId gameId, CancellationToken ct);
}
