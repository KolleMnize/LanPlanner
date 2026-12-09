namespace LanPlanner.Application.Features.Games;

public record RatingDto(
    Guid UserId,
    int Stars
);