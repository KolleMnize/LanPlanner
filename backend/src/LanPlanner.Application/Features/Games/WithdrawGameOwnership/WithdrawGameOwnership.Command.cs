using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.Games.WithdrawGameOwnership;

/// <summary>
/// Command to withdraw ownership of a game by an actor.
/// </summary>
/// <param name="GameId">The ID of the game to withdraw ownership from.</param>
public record WithdrawGameOwnershipCommand(Guid GameId) : ICommand;