namespace LanPlanner.Application.Features.Games;

/// <summary>
/// Represents a rating of a game by a user.
/// </summary>
/// <param name="UserId">The unique identifier of the user who rated the game.</param>
/// <param name="UserName">The name of the user who rated the game.</param>
/// <param name="Stars">The number of stars given.</param>
public record RatingDto(
    Guid UserId,
    string UserName,
    int Stars
);
