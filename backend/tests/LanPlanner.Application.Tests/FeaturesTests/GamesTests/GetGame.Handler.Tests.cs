using ErrorOr;
using LanPlanner.Application.Features.Games;
using LanPlanner.Application.Features.Games.GetGame;
using LanPlanner.Application.Tests.Fakes;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.FeaturesTests.GamesTests;

[TestClass]
public class GetGameHandlerTests
{
    private static GameDto CreateGameDto() => new(
        Guid.NewGuid(),
        "Catan",
        [new GameModeDto(Guid.NewGuid(), "Standard", 4, true)],
        [new RatingDto(Guid.NewGuid(), "Anna", 5)],
        [new OwnerDto(Guid.NewGuid(), "Ben")]);

    [TestMethod]
    public async Task Handle_ActorNotAuthenticated_ReturnsActorNotAuthenticated()
    {
        // arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = UserErrors.ActorNotAuthenticated,
        };
        var gameDetailsQuery = new FakeGameDetailsQuery();
        var handler = new GetGameHandler(actorProvider, gameDetailsQuery);
        var query = new GetGameQuery(Guid.NewGuid());

        // act
        var result = await handler.Handle(query, CancellationToken.None);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotAuthenticated, result.FirstError);
        Assert.AreEqual(0, gameDetailsQuery.GetByIdCalls);
    }

    [TestMethod]
    public async Task Handle_ActorNotRegistered_ReturnsActorNotRegistered()
    {
        // arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = UserErrors.ActorNotRegistered,
        };
        var gameDetailsQuery = new FakeGameDetailsQuery();
        var handler = new GetGameHandler(actorProvider, gameDetailsQuery);
        var query = new GetGameQuery(Guid.NewGuid());

        // act
        var result = await handler.Handle(query, CancellationToken.None);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotRegistered, result.FirstError);
        Assert.AreEqual(0, gameDetailsQuery.GetByIdCalls);
    }

    [TestMethod]
    public async Task Handle_EmptyGameId_ReturnsGameIdCannotBeEmpty()
    {
        // arrange
        var actorProvider = new FakeActorProvider();
        var gameDetailsQuery = new FakeGameDetailsQuery();
        var handler = new GetGameHandler(actorProvider, gameDetailsQuery);
        var query = new GetGameQuery(Guid.Empty);

        // act
        var result = await handler.Handle(query, CancellationToken.None);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.GameIdCannotBeEmpty, result.FirstError);
        Assert.AreEqual(0, gameDetailsQuery.GetByIdCalls);
    }

    [TestMethod]
    public async Task Handle_GameNotFound_ReturnsNotFound()
    {
        // arrange
        var actorProvider = new FakeActorProvider();
        var gameDetailsQuery = new FakeGameDetailsQuery();
        var handler = new GetGameHandler(actorProvider, gameDetailsQuery);
        var query = new GetGameQuery(Guid.NewGuid());

        // act
        var result = await handler.Handle(query, CancellationToken.None);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.NotFound, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_QueryFails_ReturnsError()
    {
        // arrange
        var actorProvider = new FakeActorProvider();
        var gameDetailsQuery = new FakeGameDetailsQuery(CreateGameDto())
        {
            GetByIdError = Error.Unexpected()
        };
        var handler = new GetGameHandler(actorProvider, gameDetailsQuery);
        var query = new GetGameQuery(Guid.NewGuid());

        // act
        var result = await handler.Handle(query, CancellationToken.None);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(Error.Unexpected(), result.FirstError);
    }

    [TestMethod]
    public async Task Handle_GameExists_PassesGameIdToQuery()
    {
        // arrange
        var game = CreateGameDto();
        var actorProvider = new FakeActorProvider();
        var gameDetailsQuery = new FakeGameDetailsQuery(game);
        var handler = new GetGameHandler(actorProvider, gameDetailsQuery);
        var query = new GetGameQuery(game.Id);

        // act
        var result = await handler.Handle(query, CancellationToken.None);

        // assert
        Assert.IsFalse(result.IsError);
        Assert.AreEqual(1, gameDetailsQuery.GetByIdCalls);
        Assert.AreEqual(GameId.Create(game.Id).Value, gameDetailsQuery.ReceivedGameId);
    }

    [TestMethod]
    public async Task Handle_GameExists_ReturnsDtoWithNames()
    {
        // arrange
        var game = CreateGameDto();
        var actorProvider = new FakeActorProvider();
        var gameDetailsQuery = new FakeGameDetailsQuery(game);
        var handler = new GetGameHandler(actorProvider, gameDetailsQuery);
        var query = new GetGameQuery(game.Id);

        // act
        var result = await handler.Handle(query, CancellationToken.None);

        // assert
        Assert.IsFalse(result.IsError);
        Assert.AreSame(game, result.Value.Game);
        Assert.AreEqual("Anna", result.Value.Game.Ratings[0].UserName);
        Assert.AreEqual("Ben", result.Value.Game.Owners[0].Name);
    }
}
