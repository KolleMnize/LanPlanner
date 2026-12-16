using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.LanParties;

namespace LanPlanner.Application.Features.LanParties.CastLanPartyVote;

/// <summary>
/// Command to cast a vote for a proposed game mode of a LAN party.
/// </summary>
/// <param name="LanPartyId">The ID of the LAN party.</param>
/// <param name="GameModeId">The ID of the proposed game mode.</param>
/// <param name="Direction">The vote direction. Missing or undefined values are rejected by the handler.</param>
public record CastLanPartyVoteCommand(Guid LanPartyId, Guid GameModeId, VoteDirection? Direction) : ICommand;

/// <summary>
/// Request to cast a vote for a proposed game mode of a LAN party.
/// </summary>
/// <param name="Direction">The vote direction (0 = Up, 1 = Down).</param>
public record CastLanPartyVoteRequest(VoteDirection? Direction);
