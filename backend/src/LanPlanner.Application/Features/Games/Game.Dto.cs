namespace LanPlanner.Application.Features.Games;

public record class GameDto(
Guid Id,
string Name,
List<GameModeDto> GameModes,
List<RatingDto> Ratings,
List<Guid> Owners
);