using System;
using LanPlanner.Domain.LanParties;

namespace LanPlanner.Application.Features.LanParties;

/// <summary>
/// Provides mapping methods for converting LanParty domain objects to LanPartyDto objects.
/// </summary>
internal static class LanPartyDtoMapper
{
    /// <summary>
    /// Converts a LanParty domain object to a LanPartyDto object.
    /// </summary>
    /// <param name="lanParty">The LanParty domain object to convert.</param>
    /// <returns>A LanPartyDto object representing the given LanParty.</returns>
    public static LanPartyDto LanPartyToLanPartyDto(LanParty lanParty)
    {
        return new LanPartyDto(
            lanParty.Id.Value,
            lanParty.Name.Value,
            lanParty.Start,
            lanParty.End,
            lanParty.VotingIsOpen,
            lanParty.IsEnded,
            lanParty.Participants
                .Select(p => new ParticipantDto(p.Value,
                    lanParty.Moderators.Contains(p)))
                    .ToList(),
            lanParty.Proposals.Select(p => p.Value).ToList()
        );
    }
}
