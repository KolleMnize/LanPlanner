namespace LanPlanner.Application.Features.LanParties.GetLanPartyList;

/// <summary>
/// Represents an item in the LAN party list.
/// </summary>
/// <param name="Id">The unique identifier of the LAN party.</param>
/// <param name="Name">The name of the LAN party.</param>
/// <param name="IsParticipant">Indicates if the user is a participant.</param>
/// <param name="IsEnded">Indicates if the LAN party has ended.</param>
/// <param name="Start">The start date of the LAN party.</param>
/// <param name="End">The end date of the LAN party.</param>
/// <param name="VotingIsOpen">Indicates if voting is open for the LAN party.</param>
public record LanPartyListItemDto(Guid Id, string Name, bool IsParticipant,
    bool IsEnded, DateOnly? Start, DateOnly? End, bool? VotingIsOpen);
