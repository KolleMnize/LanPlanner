using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties;
using Microsoft.Extensions.Logging;

namespace LanPlanner.Infrastructure.LiveNotifications;

public class NoOpLiveNotifier(ILogger<NoOpLiveNotifier> logger) : ILiveNotifier
{
    public Task CatalogChanged(GameId gameId, CancellationToken ct)
    {
        logger.LogInformation("Catalog changed for game {GameId}", gameId);
        return Task.CompletedTask;
    }

    public Task LanPartyChanged(LanPartyId lanPartyId, CancellationToken ct)
    {
        logger.LogInformation("Lan party changed for lan party {LanPartyId}", lanPartyId);
        return Task.CompletedTask;
    }
}
