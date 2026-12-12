using ErrorOr;
using LanPlanner.Application.Features.Games.GetGameCatalog;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.Fakes;

public class FakeGameCatalogQuery(params GameCatalogItemDto[] items) : IGameCatalogQuery
{
    public Error? GetCatalogError { get; set; }
    public int GetCatalogCalls { get; private set; }
    public UserId? ReceivedActorId { get; private set; }

    public async Task<ErrorOr<IReadOnlyList<GameCatalogItemDto>>> GetCatalog(UserId actorId, CancellationToken cancellationToken)
    {
        if (GetCatalogError is not null)
            return GetCatalogError.Value;
        GetCatalogCalls++;
        ReceivedActorId = actorId;
        return items;
    }
}