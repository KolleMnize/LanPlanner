using ErrorOr;
using LanPlanner.Application.Actors;
using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.Games;

namespace LanPlanner.Application.Features.Games.CreateGame;

public class CreateGameHandler(IActorProvider actorProvider, IGameRepository gameRepo) : ICommandHandler<CreateGameCommand, CreateGameCommandResult>
{
    public async Task<ErrorOr<CreateGameCommandResult>> Handle(CreateGameCommand command, CancellationToken ct = default)
    {
        var actor = await actorProvider.GetActor();
        if (actor.IsError)
            return actor.Errors;

        var gameName = GameName.Create(command.Name);
        if (gameName.IsError)
            return gameName.Errors;

        var maxPlayers = MaxPlayers.Create(command.MaxPlayers);
        if (maxPlayers.IsError)
            return maxPlayers.Errors;

        var nameTaken = await gameRepo.IsNameTaken(gameName.Value, ct);
        if (nameTaken.IsError)
            return nameTaken.Errors;
        if (nameTaken.Value)
            return GameErrors.NameAlreadyTaken;

        var result = new CreateGameCommandResult(GameId.New().Value.Value);
        return result;
    }
}