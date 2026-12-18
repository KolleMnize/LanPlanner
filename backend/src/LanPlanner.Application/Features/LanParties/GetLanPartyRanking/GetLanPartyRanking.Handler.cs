using ErrorOr;
using LanPlanner.Application.Actors;
using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.LanParties.Ranking;

namespace LanPlanner.Application.Features.LanParties.GetLanPartyRanking;

public class GetLanPartyRankingHandler(IActorProvider actorProvider, ILanPartyRepository lanPartyRepository, IRankingQuery rankingQuery)
    : IQueryHandler<GetLanPartyRankingQuery, GetLanPartyRankingQueryResult>
{
    public async Task<ErrorOr<GetLanPartyRankingQueryResult>> Handle(GetLanPartyRankingQuery query, CancellationToken ct = default)
    {
        var actor = await actorProvider.GetActor(ct);
        if (actor.IsError)
            return actor.Errors;

        var lanPartyId = LanPartyId.Create(query.LanPartyId);
        if (lanPartyId.IsError)
            return lanPartyId.Errors;

        var lanParty = await lanPartyRepository.GetById(lanPartyId.Value, ct);
        if (lanParty.IsError)
            return lanParty.Errors;

        if (!lanParty.Value.Participants.Contains(actor.Value.UserId))
            return LanPartyErrors.NotAParticipant;

        var queryResult = await rankingQuery.GetEntries(lanPartyId.Value, actor.Value.UserId, ct);
        if (queryResult.IsError)
            return queryResult.Errors;

        var sortedEntries = LanPartyRanking.Sort(queryResult.Value);

        return new GetLanPartyRankingQueryResult(
            sortedEntries.Select(e => RankingEntryDtoMapper.RankingEntryToRankingEntryDto(e)).ToList());
    }
}
