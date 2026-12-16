using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.LanParties.ChangeLanPartyVote;

/// <summary>
/// Command to flip the actor's vote (Up to Down or Down to Up) for a proposed game mode of a LAN party.
/// </summary>
/// <param name="LanPartyId">The ID of the LAN party.</param>
/// <param name="GameModeId">The ID of the proposed game mode.</param>
public record ChangeLanPartyVoteCommand(Guid LanPartyId, Guid GameModeId) : ICommand;
