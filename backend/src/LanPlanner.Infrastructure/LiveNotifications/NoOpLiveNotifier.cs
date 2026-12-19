using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties;
using Microsoft.Extensions.Logging;

namespace LanPlanner.Infrastructure.LiveNotifications;

/// <summary>
/// Placeholder <see cref="ILiveNotifier"/> that only logs each signal on <c>Debug</c>.
/// Replaced by the SignalR implementation in S24.
/// </summary>
/// <param name="logger">The logger the signals are written to.</param>
internal sealed class NoOpLiveNotifier(ILogger<NoOpLiveNotifier> logger) : ILiveNotifier
{
    /// <summary>
    /// Logs that the game catalog changed.
    /// </summary>
    /// <param name="gameId">The ID of the game that changed.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A completed task.</returns>
    public Task CatalogChanged(GameId gameId, CancellationToken ct)
    {
        logger.LogDebug("Catalog changed for game {GameId}", gameId);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Logs that a LAN party changed.
    /// </summary>
    /// <param name="lanPartyId">The ID of the LAN party that changed.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A completed task.</returns>
    public Task LanPartyChanged(LanPartyId lanPartyId, CancellationToken ct)
    {
        logger.LogDebug("Lan party changed for lan party {LanPartyId}", lanPartyId);
        return Task.CompletedTask;
    }
}
