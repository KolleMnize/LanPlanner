using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.LanParties.AppointLanPartyModerator;

/// <summary>
/// Command to appoint a participant as moderator of a LAN party.
/// </summary>
/// <param name="LanPartyId">The ID of the LAN party.</param>
/// <param name="UserId">The ID of the target user.</param>
public record AppointLanPartyModeratorCommand(Guid LanPartyId, Guid UserId) : ICommand;
