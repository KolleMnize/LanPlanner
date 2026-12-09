using LanPlanner.Domain.Games;

namespace LanPlanner.Application.Features.Games;

internal static class GameDtoMapper
{
    public static GameDto GameToGameDto(Game game)
    {
        var gameModes = game.GameModes
                .Select(gm =>
                new GameModeDto(gm.Id.Value, gm.Name.Value, gm.MaxPlayers.Value, gm.IsDefault))
                .ToList();
        var ratings = game.Ratings.Select(r => new RatingDto(r.UserId.Value, r.Stars.Value)).ToList();
        var owners = game.Owners.Select(o => o.Value).ToList();

        return new GameDto(
            game.Id.Value,
            game.Name.Value,
            gameModes,
            ratings,
            owners
        );
    }
}