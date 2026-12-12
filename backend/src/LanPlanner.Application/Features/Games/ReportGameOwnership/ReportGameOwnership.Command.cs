using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.Games.ReportGameOwnership;

/// <summary>
/// Command to report ownership of a game.
/// </summary>
/// <param name="GameId">The ID of the game to report ownership for.</param>
public record ReportGameOwnershipCommand(Guid GameId) : ICommand;