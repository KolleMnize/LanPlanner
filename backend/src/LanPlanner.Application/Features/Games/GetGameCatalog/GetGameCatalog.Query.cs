using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.Games.GetGameCatalog;

/// <summary>
/// Represents a query to retrieve the game catalog.
/// </summary>
/// <remarks>
/// This query does not require any parameters and retrieves the entire game catalog.
/// </remarks>
public record GetGameCatalogQuery : IQuery<GetGameCatalogQueryResult>;