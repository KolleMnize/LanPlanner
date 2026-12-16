using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.LanParties.CastLanPartyVeto;

/// <summary>
/// Command to cast the actor's veto against a proposed game mode of a LAN party.
/// </summary>
/// <param name="LanPartyId">The ID of the LAN party.</param>
/// <param name="GameModeId">The ID of the proposed game mode.</param>
public record CastLanPartyVetoCommand(Guid LanPartyId, Guid GameModeId) : ICommand;

/// <summary>
/// Request to cast the actor's veto against a proposed game mode of a LAN party.
/// </summary>
/// <param name="GameModeId">The ID of the proposed game mode. A missing value is rejected by the handler.</param>
public record CastLanPartyVetoRequest(Guid GameModeId);
