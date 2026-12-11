using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.Games.AddGameMode;


/// <summary>
/// Represents a command to add a game mode to a game.
/// </summary>
/// <param name="GameId">The unique identifier of the game to which the mode will be added.</param>
/// <param name="GameModeName">The name of the game mode to add.</param>
/// <param name="MaxPlayers">The maximum number of players for the game mode.</param>
public record AddGameModeCommand(Guid GameId, string GameModeName, int MaxPlayers) : ICommand<AddGameModeCommandResult>;

/// <summary>
/// Represents a request to add a game mode to a game.
/// </summary>
/// <param name="GameModeName">The name of the game mode to add.</param>
/// <param name="MaxPlayers">The maximum number of players for the game mode.</param>
public record AddGameModeRequest(string? GameModeName, int MaxPlayers);
