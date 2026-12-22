namespace LanPlanner.Application.Features.Games;

public record class GameDto(
    Guid Id,
    string Name,
    IReadOnlyList<GameModeDto> GameModes,
    IReadOnlyList<RatingDto> Ratings,
    IReadOnlyList<OwnerDto> Owners
);
