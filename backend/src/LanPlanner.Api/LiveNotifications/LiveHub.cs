using LanPlanner.Application.Features.LanParties.CheckLanPartyLiveAccess;
using LanPlanner.Domain.LanParties;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace LanPlanner.Api.LiveNotifications;


/// <summary>
/// Hub for managing live notifications related to LAN parties. Allows clients to join and leave LAN party groups based on their access rights.
/// </summary>
/// <param name="handler">The handler for checking live access to LAN parties.</param>
[Authorize]
public sealed class LiveHub(CheckLanPartyLiveAccessHandler handler) : Hub
{
    /// <summary>
    /// Gets the group name for a LAN party based on its ID.
    /// </summary>
    /// <param name="id">The ID of the LAN party.</param>
    /// <returns>The group name for the LAN party.</returns>
    public static string LanPartyGroup(LanPartyId id) => LanPartyGroup(id.Value);
    private static string LanPartyGroup(Guid id) => $"lan-party:{id}";

    /// <summary>
    /// Joins the client to the specified LAN party group if they have access.
    /// </summary>
    /// <param name="lanPartyId">The ID of the LAN party to join.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <exception cref="HubException"></exception>
    public async Task JoinLanParty(Guid lanPartyId)
    {
        var access = await handler.Handle(new CheckLanPartyLiveAccessQuery(lanPartyId), Context.ConnectionAborted);
        if (access.IsError)
            throw new HubException(access.FirstError.Code);
        await Groups.AddToGroupAsync(Context.ConnectionId, LanPartyGroup(lanPartyId), Context.ConnectionAborted);
    }

    /// <summary>
    /// Leaves the client from the specified LAN party group.
    /// </summary>
    /// <param name="lanPartyId">The ID of the LAN party to leave.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task LeaveLanParty(Guid lanPartyId)
        => await Groups.RemoveFromGroupAsync(Context.ConnectionId, LanPartyGroup(lanPartyId), Context.ConnectionAborted);
}
