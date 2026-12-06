using ErrorOr;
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
        var gameRepo = new InMemoryGameRepository();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CreateGameHandler(actorProvider, gameRepo, unitOfWork);
        var command = new CreateGameCommand("Test Game", 4);

        // act
        var result = await handler.Handle(command);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotRegistered, result.FirstError);
        Assert.HasCount(0, gameRepo.Games);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ActorNotRegisteredAndNameEmpty_ReturnsActorNotRegistered()
    {
        // arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = UserErrors.ActorNotRegistered
        };
        var gameRepo = new InMemoryGameRepository();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CreateGameHandler(actorProvider, gameRepo, unitOfWork);
        var command = new CreateGameCommand("", 4);

        // act
        var result = await handler.Handle(command);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotRegistered, result.FirstError);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
        Assert.HasCount(0, gameRepo.Games);
    }
    #endregion

    #region Inputs
    [TestMethod]
    public async Task Handle_NameEmpty_ReturnsNameRequired()
    {
        // arrange
        var actorProvider = new FakeActorProvider();
        var unitOfWork = new FakeUnitOfWork();
        var gameRepo = new InMemoryGameRepository();
        var handler = new CreateGameHandler(actorProvider, gameRepo, unitOfWork);
        var command = new CreateGameCommand("", 4);

        // act
        var result = await handler.Handle(command);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.NameRequired, result.FirstError);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
        Assert.HasCount(0, gameRepo.Games);
    }

    [TestMethod]
    public async Task Handle_NameTooLong_ReturnsNameTooLong()
    {
        // arrange
        var actorProvider = new FakeActorProvider();
        var unitOfWork = new FakeUnitOfWork();
        var gameRepo = new InMemoryGameRepository();
        var handler = new CreateGameHandler(actorProvider, gameRepo, unitOfWork);
        var command = new CreateGameCommand(new string('A', 101), 4);

        // act
        var result = await handler.Handle(command);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.NameTooLong, result.FirstError);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
        Assert.HasCount(0, gameRepo.Games);
    }

    [TestMethod]
    public async Task Handle_MaxPlayersZero_ReturnsMaxPlayersInvalid()
    {
        // arrange
        var actorProvider = new FakeActorProvider();
        var unitOfWork = new FakeUnitOfWork();
        var gameRepo = new InMemoryGameRepository();
        var handler = new CreateGameHandler(actorProvider, gameRepo, unitOfWork);
        var command = new CreateGameCommand("Test Game", 0);

        // act
        var result = await handler.Handle(command);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.MaxPlayersInvalid, result.FirstError);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
        Assert.HasCount(0, gameRepo.Games);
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
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CreateGameHandler(actorProvider, gameRepo, unitOfWork);
        var command = new CreateGameCommand("Existing Game", 4);

        // act
        var result = await handler.Handle(command);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.NameAlreadyTaken, result.FirstError);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
        Assert.HasCount(0, gameRepo.Games);
    }


    [TestMethod]
    public async Task Handle_NameTakenDifferentCase_ReturnsNameAlreadyTaken()
    {
        // arrange
        var actorProvider = new FakeActorProvider();
        var gameRepo = new InMemoryGameRepository([GameTestData.CreateGame("Existing Game")]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CreateGameHandler(actorProvider, gameRepo, unitOfWork);
        var command = new CreateGameCommand("existing game", 4);

        // act
        var result = await handler.Handle(command);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.NameAlreadyTaken, result.FirstError);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
        Assert.HasCount(1, gameRepo.Games);
    }

    [TestMethod]
    public async Task Handle_NameTakenWithSurroundingWhitespace_ReturnsNameAlreadyTaken()
    {
        // arrange
        var actorProvider = new FakeActorProvider();
        var gameRepo = new InMemoryGameRepository([GameTestData.CreateGame("Existing Game")]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CreateGameHandler(actorProvider, gameRepo, unitOfWork);
        var command = new CreateGameCommand("  Existing Game  ", 4);

        // act
        var result = await handler.Handle(command);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.NameAlreadyTaken, result.FirstError);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
        Assert.HasCount(1, gameRepo.Games);
    }
    #endregion

    #region successful creation tests
    [TestMethod]
    public async Task Handle_Valid_AddsGameAndSavesOnce()
    {
        // arrange
        var actorProvider = new FakeActorProvider();
        var gameRepo = new InMemoryGameRepository();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CreateGameHandler(actorProvider, gameRepo, unitOfWork);
        var command = new CreateGameCommand("New Game", 4);

        // act
        var result = await handler.Handle(command);

        // assert
        Assert.IsFalse(result.IsError);
        Assert.HasCount(1, gameRepo.Games);
        Assert.AreEqual("New Game", gameRepo.Games[0].Name.Value);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }


    [TestMethod]
    public async Task Handle_Valid_ReturnsIdOfCreatedGame()
    {
        // arrange
        var actorProvider = new FakeActorProvider();
        var gameRepo = new InMemoryGameRepository();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CreateGameHandler(actorProvider, gameRepo, unitOfWork);
        var command = new CreateGameCommand("New Game", 4);

        // act
        var result = await handler.Handle(command);

        // assert
        Assert.IsFalse(result.IsError);
        Assert.HasCount(1, gameRepo.Games);
        Assert.IsNotNull(result.Value);
        Assert.AreEqual(gameRepo.Games[0].Id.Value, result.Value.GameId);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_Valid_GameHasDefaultModeWithMaxPlayers()
    {
        // arrange
        var actorProvider = new FakeActorProvider();
        var gameRepo = new InMemoryGameRepository();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CreateGameHandler(actorProvider, gameRepo, unitOfWork);
        var command = new CreateGameCommand("New Game", 4);

        // act
        var result = await handler.Handle(command);

        // assert
        Assert.IsFalse(result.IsError);
        Assert.HasCount(1, gameRepo.Games);
        var game = gameRepo.Games[0];
        var defaultMode = game.GameModes.Single(g => g.IsDefault);
        Assert.AreEqual(4, defaultMode.MaxPlayers.Value);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_Valid_StoresTrimmedName()
    {
        // arrange
        var actorProvider = new FakeActorProvider();
        var gameRepo = new InMemoryGameRepository();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CreateGameHandler(actorProvider, gameRepo, unitOfWork);
        var command = new CreateGameCommand("  New Game  ", 4);

        // act
        var result = await handler.Handle(command);

        // assert
        Assert.IsFalse(result.IsError);
        Assert.HasCount(1, gameRepo.Games);
        Assert.AreEqual("New Game", gameRepo.Games[0].Name.Value);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }
    #endregion

    #region Error pass through
    [TestMethod]
    public async Task Handle_IsNameTakenFails_ReturnsRepositoryError()
    {
        // arrange
        var actorProvider = new FakeActorProvider();
        var gameRepo = new InMemoryGameRepository
        {
            IsNameTakenError = Error.Unexpected()
        };
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CreateGameHandler(actorProvider, gameRepo, unitOfWork);
        var command = new CreateGameCommand("New Game", 4);

        // act
        var result = await handler.Handle(command);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(Error.Unexpected(), result.FirstError);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
        Assert.HasCount(0, gameRepo.Games);
    }

    [TestMethod]
    public async Task Handle_CreateFails_ReturnsRepositoryError()
    {
        // arrange
        var actorProvider = new FakeActorProvider();
        var gameRepo = new InMemoryGameRepository
        {
            CreateError = Error.Unexpected()
        };
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CreateGameHandler(actorProvider, gameRepo, unitOfWork);
        var command = new CreateGameCommand("New Game", 4);

        // act
        var result = await handler.Handle(command);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(Error.Unexpected(), result.FirstError);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
        Assert.HasCount(0, gameRepo.Games);
    }

    [TestMethod]
    public async Task Handle_SaveFails_ReturnsUnitOfWorkError()
    {
        // arrange
        var actorProvider = new FakeActorProvider();
        var gameRepo = new InMemoryGameRepository();
        var unitOfWork = new FakeUnitOfWork
        {
            ErrorToReturn = Error.Unexpected()
        };
        var handler = new CreateGameHandler(actorProvider, gameRepo, unitOfWork);
        var command = new CreateGameCommand("New Game", 4);

        // act
        var result = await handler.Handle(command);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(Error.Unexpected(), result.FirstError);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }
    #endregion
}