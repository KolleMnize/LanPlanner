using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.LanParties.RemoveLanPartyVote;

/// <summary>
/// Command to remove the actor's vote for a proposed game mode of a LAN party.
/// </summary>
/// <param name="LanPartyId">The ID of the LAN party.</param>
/// <param name="GameModeId">The ID of the proposed game mode.</param>
public record RemoveLanPartyVoteCommand(Guid LanPartyId, Guid GameModeId) : ICommand;
