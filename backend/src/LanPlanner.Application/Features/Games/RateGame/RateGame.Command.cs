using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.Games.RateGame;
/// <summary>
/// Command to rate a game with a specified number of stars.
/// </summary>
/// <param name="GameId">The ID of the game to rate.</param>
/// <param name="Stars">The number of stars to rate the game with.</param>
public record RateGameCommand(Guid GameId, int Stars) : ICommand;

/// <summary>
/// Request to rate a game with a specified number of stars.
/// </summary>
/// <param name="Stars">The number of stars to rate the game with.</param>
public record RateGameRequest(int Stars);