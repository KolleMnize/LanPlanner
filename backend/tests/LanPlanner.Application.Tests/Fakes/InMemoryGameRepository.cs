using ErrorOr;
using LanPlanner.Domain.Games;

namespace LanPlanner.Application.Tests.Fakes;

public class InMemoryGameRepository(params Game[] initialGames) : IGameRepository
{
    private readonly List<Game> games = [.. initialGames];
    public IReadOnlyList<Game> Games => games;

    public Error? CreateError { get; set; }
    public Error? GetByIdError { get; set; }
    public Error? IsNameTakenError { get; set; }
    public Error? GameModeExistsError { get; set; }
    public Error? RemoveError { get; set; }

    public async Task<ErrorOr<Success>> Create(Game aggregate, CancellationToken cancellationToken)
    {
        if (CreateError is not null)
            return CreateError.Value;

        games.Add(aggregate);
        return Result.Success;
    }

    public async Task<ErrorOr<Game>> GetById(GameId id, CancellationToken cancellationToken)
    {
        if (GetByIdError is not null)
            return GetByIdError.Value;

        var game = games.FirstOrDefault(g => g.Id == id);
        return game is not null ? game : GameErrors.NotFound;
    }

    public async Task<ErrorOr<bool>> IsNameTaken(GameName name, GameId? excludeGameId, CancellationToken cancellationToken)
    {
        if (IsNameTakenError is not null)
            return IsNameTakenError.Value;

        var isTaken = games.Any(g => g.Name.Normalized == name.Normalized && g.Id != excludeGameId);
        return isTaken;
    }

    public async Task<ErrorOr<bool>> GameModeExists(GameModeId gameModeId, CancellationToken cancellationToken)
    {
        if (GameModeExistsError is not null)
            return GameModeExistsError.Value;

        return games.SelectMany(g => g.GameModes).Any(m => m.Id == gameModeId);
    }

    public async Task<ErrorOr<Success>> Remove(Game aggregate, CancellationToken cancellationToken)
    {
        if (RemoveError is not null)
            return RemoveError.Value;

        games.Remove(aggregate);
        return Result.Success;
    }
}