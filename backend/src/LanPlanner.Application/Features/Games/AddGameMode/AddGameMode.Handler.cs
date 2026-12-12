using ErrorOr;
using LanPlanner.Application.Actors;
using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.SharedKernel;

namespace LanPlanner.Application.Features.Games.AddGameMode;

/// <summary>
/// Handles the addition of a game mode to a game.
/// </summary>
/// <param name="actorProvider">Provides the current actor performing the operation.</param>
/// <param name="gameRepository">Repository for accessing game entities.</param>
/// <param name="unitOfWork">Unit of work for committing changes to the database.</param>
public class AddGameModeHandler(IActorProvider actorProvider, IGameRepository gameRepository, IUnitOfWork unitOfWork) : ICommandHandler<AddGameModeCommand, AddGameModeCommandResult>
{
    /// <summary>
    /// Handles the addition of a game mode to a game.
    /// </summary>
    /// <param name="command">The command containing the details of the game mode to add.</param>
    /// <param name="ct">Cancellation token for the operation.</param>
    /// <returns>An ErrorOr containing the result of the addition operation.</returns>
    public async Task<ErrorOr<AddGameModeCommandResult>> Handle(AddGameModeCommand command, CancellationToken ct = default)
    {
        var actor = await actorProvider.GetActor(ct);
        if (actor.IsError)
            return actor.Errors;

        var gameId = GameId.Create(command.GameId);
        if (gameId.IsError)
            return gameId.Errors;

        var game = await gameRepository.GetById(gameId.Value, ct);
        if (game.IsError)
            return game.Errors;

        var gameModeName = GameModeName.Create(command.GameModeName);
        if (gameModeName.IsError)
            return gameModeName.Errors;

        var maxPlayers = MaxPlayers.Create(command.MaxPlayers);
        if (maxPlayers.IsError)
            return maxPlayers.Errors;

        var addedGameModeResult = game.Value.AddMode(gameModeName.Value, maxPlayers.Value);
        if (addedGameModeResult.IsError)
            return addedGameModeResult.Errors;

        var result = await unitOfWork.SaveChanges(ct);
        if (result.IsError)
            return result.Errors;

        return new AddGameModeCommandResult(addedGameModeResult.Value.Value);
    }
}
