using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.LanParties.ChangeLanPartyDetails;

/// <summary>
/// Command to change the details of an existing LAN party.
/// </summary>
/// <param name="LanPartyId">The ID of the LAN party to change.</param>
/// <param name="Name">The new name of the LAN party.</param>
/// <param name="Start">The new start date of the LAN party.</param>
/// <param name="End">The new end date of the LAN party.</param>
public record ChangeLanPartyDetailsCommand(Guid LanPartyId, string Name, DateOnly Start, DateOnly End) : ICommand;

/// <summary>
/// Request to change the details of an existing LAN party.
/// </summary>
/// <param name="Name">The new name of the LAN party.</param>
/// <param name="Start">The new start date of the LAN party.</param>
/// <param name="End">The new end date of the LAN party.</param>
public record ChangeLanPartyDetailsRequest(string? Name, DateOnly Start, DateOnly End);