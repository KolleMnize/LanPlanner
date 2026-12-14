using ErrorOr;
using LanPlanner.Application.Actors;
using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.LanParties.GetLanPartyList;

/// <summary>
/// Handles the retrieval of a list of LAN parties for the current actor.
/// </summary>
/// <param name="actorProvider">The provider for the current actor.</param>
/// <param name="lanPartyListQuery">The query interface for retrieving LAN party lists.</param>
public class GetLanPartyListHandler(IActorProvider actorProvider, ILanPartyListQuery lanPartyListQuery)
    : IQueryHandler<GetLanPartyListQuery, GetLanPartyListQueryResult>
{
    /// <summary>
    /// Handles the GetLanPartyListQuery and returns the result.
    /// </summary>
    /// <param name="query">The query containing the parameters for retrieving the LAN party list.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>The result of the query, containing the list of LAN parties or errors.</returns>
    public async Task<ErrorOr<GetLanPartyListQueryResult>> Handle(GetLanPartyListQuery query, CancellationToken ct = default)
    {
        var actor = await actorProvider.GetActor(ct);
        if (actor.IsError)
            return actor.Errors;

        var queryResult = await lanPartyListQuery.GetList(actor.Value.UserId, ct);
        if (queryResult.IsError)
            return queryResult.Errors;

        return new GetLanPartyListQueryResult(queryResult.Value);
    }
}
