using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.Games.RemoveGameMode;

/// <summary>
/// Command to remove a game mode from a game.
/// </summary>
/// <param name="GameId">The ID of the game from which to remove the game mode.</param>
/// <param name="GameModeId">The ID of the game mode to remove.</param>
public record RemoveGameModeCommand(Guid GameId, Guid GameModeId) : ICommand;