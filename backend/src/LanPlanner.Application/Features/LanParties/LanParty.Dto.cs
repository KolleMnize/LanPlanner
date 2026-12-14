namespace LanPlanner.Application.Features.LanParties;

/// <summary>
/// Represents a LAN party with its details, participants, and proposed game modes.
/// </summary>
/// <param name="Id">The unique identifier of the LAN party.</param>
/// <param name="Name">The name of the LAN party.</param>
/// <param name="Start">The start date of the LAN party.</param>
/// <param name="End">The end date of the LAN party.</param>
/// <param name="VotingIsOpen">Indicates whether voting for game modes is open.</param>
/// <param name="IsEnded">Indicates whether the LAN party has ended.</param>
/// <param name="Participants">The list of participants in the LAN party.</param>
/// <param name="ProposedGameModeIds">The list of proposed game mode IDs for the LAN party.</param>
public record LanPartyDto(Guid Id, string Name, DateOnly Start, DateOnly End, bool VotingIsOpen, bool IsEnded,
    IReadOnlyList<ParticipantDto> Participants, IReadOnlyList<Guid> ProposedGameModeIds);
