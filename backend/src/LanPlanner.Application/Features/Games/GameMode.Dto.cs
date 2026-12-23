namespace LanPlanner.Application.Features.Games;

public record GameModeDto(
    Guid Id,
    string Name,
    int MaxPlayers,
    bool IsDefault
);