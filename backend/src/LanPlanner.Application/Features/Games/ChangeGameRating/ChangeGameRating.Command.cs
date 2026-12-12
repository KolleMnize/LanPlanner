using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.Games.ChangeGameRating;

/// <summary>
/// Command to change the rating of a game.
/// </summary>
/// <param name="GameId">The ID of the game to change the rating for.</param>
/// <param name="NewStars">The new rating value.</param>
public record ChangeGameRatingCommand(Guid GameId, int NewStars) : ICommand;

/// <summary>
/// Request to change the rating of a game.
/// </summary>
/// <param name="NewStars">The new rating value.</param>
public record ChangeGameRatingRequest(int NewStars);