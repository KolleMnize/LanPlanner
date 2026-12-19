using ErrorOr;
using LanPlanner.Application.Actors;
using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.LanParties;

namespace LanPlanner.Application.Features.LanParties.CheckLanPartyLiveAccess;

/// <summary>
/// Handles the check for live access to a LAN party. Returns success if the actor is a participant, otherwise returns an appropriate error.
/// </summary>
/// <param name="actorProvider">The provider for the current actor.</param>
/// <param name="lanPartyRepository">The repository for accessing LAN party data.</param>
public class CheckLanPartyLiveAccessHandler(IActorProvider actorProvider, ILanPartyRepository lanPartyRepository)
    : IQueryHandler<CheckLanPartyLiveAccessQuery, Success>
{

    /// <summary>
    /// Handles the check for live access to a LAN party. Returns success if the actor is a participant, otherwise returns an appropriate error.
    /// </summary>
    /// <param name="query">The query containing the LAN party ID to check access for.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>A result indicating success if the actor has access, or an error otherwise.</returns>
    public async Task<ErrorOr<Success>> Handle(CheckLanPartyLiveAccessQuery query, CancellationToken ct = default)
    {
        var actor = await actorProvider.GetActor(ct);
        if (actor.IsError)
            return actor.Errors;

        var lanPartyId = LanPartyId.Create(query.LanPartyId);
        if (lanPartyId.IsError)
            return lanPartyId.Errors;

        var lanParty = await lanPartyRepository.GetById(lanPartyId.Value, ct);
        if (lanParty.IsError)
            return LanPartyErrors.NotFound;

        if (!lanParty.Value.Participants.Contains(actor.Value.UserId))
            return LanPartyErrors.NotAParticipant;

        return Result.Success;
    }
}
