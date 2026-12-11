using ErrorOr;
using LanPlanner.Application.Actors;
using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.SharedKernel;

namespace LanPlanner.Application.Features.Games.CreateGame;

public class CreateGameHandler(IActorProvider actorProvider, IGameRepository gameRepo, IUnitOfWork unitOfWork) : ICommandHandler<CreateGameCommand, CreateGameCommandResult>
{
    public async Task<ErrorOr<CreateGameCommandResult>> Handle(CreateGameCommand command, CancellationToken ct = default)
    {
        var actor = await actorProvider.GetActor(ct);
        if (actor.IsError)
            return actor.Errors;

        var gameName = GameName.Create(command.Name);
        if (gameName.IsError)
            return gameName.Errors;

        var maxPlayers = MaxPlayers.Create(command.MaxPlayers);
        if (maxPlayers.IsError)
            return maxPlayers.Errors;

        var nameTaken = await gameRepo.IsNameTaken(gameName.Value, null, ct);
        if (nameTaken.IsError)
            return nameTaken.Errors;
        if (nameTaken.Value)
            return GameErrors.NameAlreadyTaken;

        var game = Game.Create(GameId.New(), gameName.Value, maxPlayers.Value);
        if (game.IsError)
            return game.Errors;

        var createResult = await gameRepo.Create(game.Value, ct);
        if (createResult.IsError)
            return createResult.Errors;

        var saveResult = await unitOfWork.SaveChanges(ct);
        if (saveResult.IsError)
            return saveResult.Errors;

        var result = new CreateGameCommandResult(game.Value.Id.Value);
        return result;
    }
}