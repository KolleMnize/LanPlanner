using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.LanParties.ProposeGameMode;

/// <summary>
/// Command to propose a game mode for a LAN party.
/// </summary>
/// <param name="LanPartyId">The ID of the LAN party.</param>
/// <param name="GameModeId">The ID of the game mode to propose.</param>
public record ProposeGameModeCommand(Guid LanPartyId, Guid GameModeId) : ICommand;
