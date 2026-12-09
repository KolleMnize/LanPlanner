using ErrorOr;
using LanPlanner.Application.Actors;
using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.Games;

namespace LanPlanner.Application.Features.Games.GetGame;

public class GetGameHandler(IActorProvider actorProvider, IGameRepository gameRepository) : IQueryHandler<GetGameQuery, GetGameQueryResult>
{
    public async Task<ErrorOr<GetGameQueryResult>> Handle(GetGameQuery query, CancellationToken ct = default)
    {
        var actor = await actorProvider.GetActor(ct);
        if (actor.IsError)
            return actor.Errors;

        var gameIdResult = GameId.Create(query.GameId);
        if (gameIdResult.IsError)
            return gameIdResult.Errors;

        var gameResult = await gameRepository.GetById(gameIdResult.Value, ct);
        if (gameResult.IsError)
            return gameResult.Errors;

        return new GetGameQueryResult(GameDtoMapper.GameToGameDto(gameResult.Value));
    }
}