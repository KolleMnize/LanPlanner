using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.Games.RemoveGameRating;

/// <summary>
/// Command to remove a user's rating for a specific game.
/// </summary>
/// <param name="GameId">The ID of the game for which the rating should be removed.</param>
public record RemoveGameRatingCommand(Guid GameId) : ICommand;