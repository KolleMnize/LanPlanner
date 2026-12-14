using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.LanParties.CloseLanPartyVoting;

/// <summary>
/// Command to close the voting of a LAN party.
/// </summary>
/// <param name="LanPartyId">The ID of the LAN party.</param>
public record CloseLanPartyVotingCommand(Guid LanPartyId) : ICommand;
