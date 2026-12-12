namespace LanPlanner.Application.Features.Games.GetGameCatalog;

/// <summary>
/// Represents the result of a query for the game catalog.
/// </summary>
/// <param name="Games">The list of games in the catalog.</param>
public record GetGameCatalogQueryResult(IReadOnlyList<GameCatalogItemDto> Games);