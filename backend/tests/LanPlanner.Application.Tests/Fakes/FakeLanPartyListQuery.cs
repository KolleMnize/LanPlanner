using ErrorOr;
using LanPlanner.Application.Features.LanParties.GetLanPartyList;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.Fakes;

public class FakeLanPartyListQuery(params LanPartyListItemDto[] items) : ILanPartyListQuery
{
    public Error? GetListError { get; set; }
    public int GetListCalls { get; private set; }
    public UserId? ReceivedActorId { get; private set; }

    public async Task<ErrorOr<IReadOnlyList<LanPartyListItemDto>>> GetList(UserId actorId, CancellationToken ct)
    {
        GetListCalls++;

        if (GetListError is not null)
            return GetListError.Value;

        ReceivedActorId = actorId;
        return items;
    }
}
