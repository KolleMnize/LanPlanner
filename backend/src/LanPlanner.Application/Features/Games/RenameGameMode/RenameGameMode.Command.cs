
using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.Games.RenameGameMode;

/// <summary>
/// Command to rename a game mode within a game.
/// </summary>
/// <param name="GameId">The ID of the game containing the mode to rename.</param>
/// <param name="GameModeId">The ID of the game mode to rename.</param>
/// <param name="NewGameModeName">The new name for the game mode.</param>
public record RenameGameModeCommand(Guid GameId, Guid GameModeId, string NewGameModeName) : ICommand;

/// <summary>
/// Request to rename a game mode within a game.
/// </summary>
/// <param name="NewGameModeName">The new name for the game mode.</param>
public record RenameGameModeRequest(string? NewGameModeName);