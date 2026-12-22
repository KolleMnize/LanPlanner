namespace LanPlanner.Application.Features.Games;

/// <summary>
/// Represents a user who owns a game.
/// </summary>
/// <param name="UserId">The unique identifier of the owner.</param>
/// <param name="Name">The name of the owner.</param>
public record OwnerDto(Guid UserId, string Name);
