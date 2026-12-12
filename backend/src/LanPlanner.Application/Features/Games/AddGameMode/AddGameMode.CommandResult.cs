namespace LanPlanner.Application.Features.Games.AddGameMode;

/// <summary>
/// Represents the result of adding a game mode to a game.
/// </summary>
/// <param name="GameModeId">The unique identifier of the added game mode.</param>
public record AddGameModeCommandResult(Guid GameModeId);
