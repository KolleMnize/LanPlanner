namespace LanPlanner.Application.Features.Games.GetGameCatalog;

/// <summary>
/// Represents a game item in the catalog.
/// </summary>
/// <param name="Id">The unique identifier of the game.</param>
/// <param name="Name">The name of the game.</param>
/// <param name="AverageStars">The average star rating of the game.</param>
/// <param name="RatingCount">The number of ratings the game has received.</param>
/// <param name="OwnerCount">The number of users who own the game.</param>
/// <param name="GameModeCount">The number of game modes available for the game.</param>
/// <param name="IsOwnedByMe">Indicates whether the game is owned by the current user.</param>
public record GameCatalogItemDto(
    Guid Id,
    string Name,
    double? AverageStars,
    int RatingCount,
    int OwnerCount,
    int GameModeCount,
    bool IsOwnedByMe);