using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties;

namespace LanPlanner.Application.Tests.Fakes;

public class FakeLiveNotifier : ILiveNotifier
{

    public int LanPartyChangedCalls { get; private set; }

    public int CatalogChangedCalls { get; private set; }
    public required Exception ExceptionToThrow { get; set; }


    public Task CatalogChanged(GameId gameId, CancellationToken ct)
    {
        CatalogChangedCalls++;
        if (ExceptionToThrow != null)
        {
            throw ExceptionToThrow;
        }
        return Task.CompletedTask;
    }

    public Task LanPartyChanged(LanPartyId lanPartyId, CancellationToken ct)
    {
        LanPartyChangedCalls++;
        if (ExceptionToThrow != null)
        {
            throw ExceptionToThrow;
        }
        return Task.CompletedTask;
    }
}
