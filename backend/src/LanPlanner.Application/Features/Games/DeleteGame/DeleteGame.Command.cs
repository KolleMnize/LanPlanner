using ErrorOr;
using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.Games.DeleteGame;

/// <summary>
/// Represents a command to delete a game.
/// </summary>
/// <param name="GameId">The ID of the game to delete.</param>
public record DeleteGameCommand(Guid GameId) : ICommand<Deleted>;
