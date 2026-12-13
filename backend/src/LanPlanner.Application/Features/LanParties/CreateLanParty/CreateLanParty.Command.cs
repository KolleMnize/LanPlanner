using LanPlanner.Application.Interfaces;

namespace LanPlanner.Application.Features.LanParties.CreateLanParty;

/// <summary>
/// Command to create a new LAN party.
/// </summary>
/// <param name="Name">The name of the LAN party.</param>
/// <param name="Start">The start date of the LAN party.</param>
/// <param name="End">The end date of the LAN party.</param>
public record CreateLanPartyCommand(string Name, DateOnly Start, DateOnly End) : ICommand<CreateLanPartyCommandResult>;

/// <summary>
/// Request to create a new LAN party.
/// </summary>
/// <param name="Name">The name of the LAN party.</param>
/// <param name="Start">The start date of the LAN party.</param>
/// <param name="End">The end date of the LAN party.</param>
public record CreateLanPartyRequest(string? Name, DateOnly Start, DateOnly End);