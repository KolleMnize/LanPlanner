using LanPlanner.Application.Features.Games.CreateGame;
using LanPlanner.Application.Tests.Fakes;
using LanPlanner.Application.Tests.TestData;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.FeaturesTests.GamesTests;

[TestClass]
public class CreateGameHandlerTests
{
    #region Rights 

    [TestMethod]
    public async Task Handle_ActorNotRegistered_ReturnsActorNotRegistered()
    {
        // arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = UserErrors.ActorNotRegistered
        };
        var handler = new CreateGameHandler(actorProvider, new InMemoryGameRepository());
        var command = new CreateGameCommand("Test Game", 4);

        // act
        var result = await handler.Handle(command);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotRegistered, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_ActorNotRegisteredAndNameEmpty_ReturnsActorNotRegistered()
    {
        // arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = UserErrors.ActorNotRegistered
        };
        var handler = new CreateGameHandler(actorProvider, new InMemoryGameRepository());
        var command = new CreateGameCommand("", 4);

        // act
        var result = await handler.Handle(command);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotRegistered, result.FirstError);
    }
    #endregion

    #region Inputs
    [TestMethod]
    public async Task Handle_NameEmpty_ReturnsNameRequired()
    {
        // arrange
        var actorProvider = new FakeActorProvider();
        var handler = new CreateGameHandler(actorProvider, new InMemoryGameRepository());
        var command = new CreateGameCommand("", 4);

        // act
        var result = await handler.Handle(command);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.NameRequired, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_NameTooLong_ReturnsNameTooLong()
    {
        // arrange
        var actorProvider = new FakeActorProvider();
        var handler = new CreateGameHandler(actorProvider, new InMemoryGameRepository());
        var command = new CreateGameCommand(new string('A', 101), 4);

        // act
        var result = await handler.Handle(command);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.NameTooLong, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_MaxPlayersZero_ReturnsMaxPlayersInvalid()
    {
        // arrange
        var actorProvider = new FakeActorProvider();
        var handler = new CreateGameHandler(actorProvider, new InMemoryGameRepository());
        var command = new CreateGameCommand("Test Game", 0);

        // act
        var result = await handler.Handle(command);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.MaxPlayersInvalid, result.FirstError);
    }
    #endregion

    #region Inputs against state
    [TestMethod]
    public async Task Handle_NameAlreadyTaken_ReturnsNameAlreadyTaken()
    {
        // arrange
        var actorProvider = new FakeActorProvider();
        var gameRepo = new InMemoryGameRepository
        {
            IsNameTakenError = GameErrors.NameAlreadyTaken
        };
        var handler = new CreateGameHandler(actorProvider, gameRepo);
        var command = new CreateGameCommand("Existing Game", 4);

        // act
        var result = await handler.Handle(command);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.NameAlreadyTaken, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_NameTakenDifferentCase_ReturnsNameAlreadyTaken()
    {
        // arrange
        var actorProvider = new FakeActorProvider();
        var gameRepo = new InMemoryGameRepository([GameTestData.CreateGame("Existing Game")]);
        var handler = new CreateGameHandler(actorProvider, gameRepo);
        var command = new CreateGameCommand("existing game", 4);

        // act
        var result = await handler.Handle(command);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.NameAlreadyTaken, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_NameTakenWithSurroundingWhitespace_ReturnsNameAlreadyTaken()
    {
        // arrange
        var actorProvider = new FakeActorProvider();
        var gameRepo = new InMemoryGameRepository([GameTestData.CreateGame("Existing Game")]);
        var handler = new CreateGameHandler(actorProvider, gameRepo);
        var command = new CreateGameCommand("  Existing Game  ", 4);

        // act
        var result = await handler.Handle(command);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.NameAlreadyTaken, result.FirstError);
    }
    #endregion





}