using ErrorOr;
using LanPlanner.Application.Actors;
using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.LanParties;

namespace LanPlanner.Application.Features.LanParties.GetLanParty;

/// <summary>
/// Handles the query for retrieving a specific LAN party.
/// </summary>
/// <param name="actorProvider">The provider for retrieving the current actor.</param>
/// <param name="lanPartyRepository">The repository for accessing LAN party data.</param>
public class GetLanPartyHandler(IActorProvider actorProvider, ILanPartyRepository lanPartyRepository) : IQueryHandler<GetLanPartyQuery, GetLanPartyQueryResult>
{
    /// <summary>
    /// Handles the retrieval of a specific LAN party based on the provided query.
    /// </summary>
    /// <param name="query">The query containing the LAN party ID to retrieve.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>The result of the query wrapped in an ErrorOr object.</returns>
    public async Task<ErrorOr<GetLanPartyQueryResult>> Handle(GetLanPartyQuery query, CancellationToken ct = default)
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

        if (lanParty.Value.Participants.All(p => p != actor.Value.UserId))
            return LanPartyErrors.NotAParticipant;

        return new GetLanPartyQueryResult(LanPartyDtoMapper.LanPartyToLanPartyDto(lanParty.Value));
    }
}
