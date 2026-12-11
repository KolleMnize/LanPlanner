using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.Games.ChangeGameModeMaxPlayers;

/// <summary>
/// Command to change the maximum number of players for a specific game mode.
/// </summary>
/// <param name="GameId">The ID of the game.</param>
/// <param name="GameModeId">The ID of the game mode.</param>
/// <param name="MaxPlayers">The new maximum number of players.</param>
public record ChangeGameModeMaxPlayersCommand(Guid GameId, Guid GameModeId, int MaxPlayers) : ICommand;

/// <summary>
/// Request to change the maximum number of players for a specific game mode.
/// </summary>
/// <param name="MaxPlayers">The new maximum number of players.</param>
public record ChangeGameModeMaxPlayersRequest(int MaxPlayers);