using ErrorOr;
using LanPlanner.Application.Features.Games;
using LanPlanner.Application.Features.Games.GetGame;
using LanPlanner.Domain.Games;

namespace LanPlanner.Application.Tests.Fakes;

public class FakeGameDetailsQuery(params GameDto[] games) : IGameDetailsQuery
{
    public Error? GetByIdError { get; set; }
    public int GetByIdCalls { get; private set; }
    public GameId? ReceivedGameId { get; private set; }

    public async Task<ErrorOr<GameDto>> GetById(GameId gameId, CancellationToken cancellationToken)
    {
        GetByIdCalls++;
        ReceivedGameId = gameId;

        if (GetByIdError is not null)
            return GetByIdError.Value;

        var game = games.FirstOrDefault(g => g.Id == gameId.Value);
        if (game is null)
            return GameErrors.NotFound;

        return game;
    }
}
