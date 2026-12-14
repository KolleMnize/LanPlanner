using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.LanParties.DismissLanPartyModerator;

/// <summary>
/// Command to dismiss a moderator of a LAN party.
/// </summary>
/// <param name="LanPartyId">The ID of the LAN party.</param>
/// <param name="UserId">The ID of the target user.</param>
public record DismissLanPartyModeratorCommand(Guid LanPartyId, Guid UserId) : ICommand;
