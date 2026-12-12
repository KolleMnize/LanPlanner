using ErrorOr;
using LanPlanner.Application.Actors;
using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.Games.GetGameCatalog;

/// <summary>
/// Handles the retrieval of the game catalog for the authenticated actor.
/// </summary>
/// <param name="actorProvider">The provider for the authenticated actor.</param>
/// <param name="gameCatalogQuery">The query interface for retrieving the game catalog.</param>
public class GetGameCatalogHandler(IActorProvider actorProvider, IGameCatalogQuery gameCatalogQuery)
    : IQueryHandler<GetGameCatalogQuery, GetGameCatalogQueryResult>
{
    /// <summary>
    /// Handles the GetGameCatalogQuery and returns the result containing the game catalog for the authenticated actor.
    /// </summary>
    /// <param name="query">The query containing the request for the game catalog.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>The result containing the game catalog or errors if the operation fails.</returns>
    public async Task<ErrorOr<GetGameCatalogQueryResult>> Handle(GetGameCatalogQuery query, CancellationToken ct = default)
    {
        var actor = await actorProvider.GetActor(ct);
        if (actor.IsError)
            return actor.Errors;

        var queryResult = await gameCatalogQuery.GetCatalog(actor.Value.UserId, ct);
        if (queryResult.IsError)
            return queryResult.Errors;

        return new GetGameCatalogQueryResult(queryResult.Value);
    }
}