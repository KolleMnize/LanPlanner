using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties;

namespace LanPlanner.Application.Tests.Fakes;

public class FakeLiveNotifier : ILiveNotifier
{
    private readonly List<LanPartyId> _lanPartyChangedIds = [];
    private readonly List<GameId> _catalogChangedIds = [];

    public IReadOnlyList<LanPartyId> LanPartyChangedIds => _lanPartyChangedIds;

    public IReadOnlyList<GameId> CatalogChangedIds => _catalogChangedIds;

    public Exception? ExceptionToThrow { get; set; }

    public Task CatalogChanged(GameId gameId, CancellationToken ct)
    {
        _catalogChangedIds.Add(gameId);
        if (ExceptionToThrow != null)
        {
            throw ExceptionToThrow;
        }
        return Task.CompletedTask;
    }

    public Task LanPartyChanged(LanPartyId lanPartyId, CancellationToken ct)
    {
        _lanPartyChangedIds.Add(lanPartyId);
        if (ExceptionToThrow != null)
        {
            throw ExceptionToThrow;
        }
        return Task.CompletedTask;
    }
}
