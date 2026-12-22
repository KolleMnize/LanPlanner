using ErrorOr;
using LanPlanner.Application.Actors;
using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.LanParties;

namespace LanPlanner.Application.Features.LanParties.GetLanParty;

/// <summary>
/// Handles the query for retrieving a specific LAN party.
/// </summary>
/// <param name="actorProvider">The provider for retrieving the current actor.</param>
/// <param name="lanPartyDetailsQuery">The query for reading LAN party details with participant names.</param>
public class GetLanPartyHandler(IActorProvider actorProvider, ILanPartyDetailsQuery lanPartyDetailsQuery) : IQueryHandler<GetLanPartyQuery, GetLanPartyQueryResult>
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

        var lanParty = await lanPartyDetailsQuery.GetById(lanPartyId.Value, ct);
        if (lanParty.IsError)
            return lanParty.Errors;

        // R1: only participants may see the details, including the names of the other participants.
        if (lanParty.Value.Participants.All(p => p.UserId != actor.Value.UserId.Value))
            return LanPartyErrors.NotAParticipant;

        return new GetLanPartyQueryResult(lanParty.Value);
    }
}
