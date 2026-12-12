using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.Games;

namespace LanPlanner.Application.Features.Games.RenameGame;

/// <summary>
/// Represents a command to rename a game.
/// </summary>
/// <param name="GameId">The unique identifier of the game to rename.</param>
/// <param name="NewName">The new name for the game.</param>
public record RenameGameCommand(Guid GameId, string NewName) : ICommand;

/// <summary>
/// Represents a request to rename a game.
/// </summary>
/// <param name="Name">The new name for the game.</param>
public record RenameGameRequest(string? Name);