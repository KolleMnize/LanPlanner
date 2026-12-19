using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties;
using Microsoft.AspNetCore.SignalR;

namespace LanPlanner.Api.LiveNotifications;

internal sealed class SignalRLiveNotifier(IHubContext<LiveHub> hubContext) : ILiveNotifier
{
    public async Task CatalogChanged(GameId gameId, CancellationToken ct)
    {
        await hubContext.Clients.All.SendAsync("CatalogChanged", gameId.Value, ct);
    }

    public async Task LanPartyChanged(LanPartyId lanPartyId, CancellationToken ct)
    {
        await hubContext.Clients.Group(LiveHub.LanPartyGroup(lanPartyId)).SendAsync("LanPartyChanged", lanPartyId.Value, ct);
    }
}
