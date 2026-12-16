using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.LanParties.RemoveLanPartyProposal;

/// <summary>
/// Command to remove a game mode proposal from a LAN party.
/// </summary>
/// <param name="LanPartyId">The ID of the LAN party.</param>
/// <param name="GameModeId">The ID of the proposed game mode.</param>
public record RemoveLanPartyProposalCommand(Guid LanPartyId, Guid GameModeId) : ICommand;
