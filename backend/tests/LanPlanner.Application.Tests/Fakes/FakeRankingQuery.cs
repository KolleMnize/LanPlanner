using ErrorOr;
using LanPlanner.Application.Features.LanParties.GetLanPartyRanking;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.LanParties.Ranking;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.Fakes;

public class FakeRankingQuery(params RankingEntry[] entries) : IRankingQuery
{
    public Error? GetEntriesError { get; set; }
    public int GetEntriesCalls { get; set; }
    public UserId? ReceivedActorId { get; private set; }
    public async Task<ErrorOr<IReadOnlyList<RankingEntry>>> GetEntries(LanPartyId lanPartyId, UserId actorId, CancellationToken cancellationToken)
    {
        GetEntriesCalls++;

        if (GetEntriesError is not null)
        {
            return GetEntriesError.Value;
        }

        ReceivedActorId = actorId;
        return entries;
    }
}
