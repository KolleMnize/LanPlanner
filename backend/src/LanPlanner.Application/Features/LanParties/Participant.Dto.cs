namespace LanPlanner.Application.Features.LanParties;

/// <summary>
/// Represents a participant in a LAN party, including their user ID and moderator status.
/// </summary>
/// <param name="UserId">The unique identifier of the user.</param>
/// <param name="IsModerator">Indicates whether the participant is a moderator.</param>
public record ParticipantDto(Guid UserId, bool IsModerator);
