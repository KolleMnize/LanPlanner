using ErrorOr;
using LanPlanner.Application.Actors;
using LanPlanner.Application.Features.Games.RenameGame;
using LanPlanner.Application.Tests.Fakes;
using LanPlanner.Application.Tests.TestData;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.FeaturesTests.GamesTests;

[TestClass]
public class RenameGameHandlerTests
{
    [TestMethod]
    public async Task Handle_ActorNotAuthenticated_ReturnsActorNotAuthenticated()
    {
        //arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = UserErrors.ActorNotAuthenticated,
        };
        var game = GameTestData.CreateGame();
        var originalName = game.Name.Value;
        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RenameGameHandler(actorProvider, gameRepository, unitOfWork);
        var command = new RenameGameCommand(game.Id.Value, "New Game Name");
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotAuthenticated, result.Errors.First());
        Assert.AreEqual(originalName, game.Name.Value);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }
    [TestMethod]
    public async Task Handle_ActorNotRegistered_ReturnsActorNotRegistered()
    {
        //arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = UserErrors.ActorNotRegistered,
        };
        var game = GameTestData.CreateGame();
        var originalName = game.Name.Value;
        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RenameGameHandler(actorProvider, gameRepository, unitOfWork);
        var command = new RenameGameCommand(game.Id.Value, "New Game Name");
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotRegistered, result.Errors.First());
        Assert.AreEqual(originalName, game.Name.Value);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_EmptyGameId_ReturnsGameIdCannotBeEmpty()
    {
        //arrange
        var actorProvider = new FakeActorProvider();
        var game = GameTestData.CreateGame();
        var originalName = game.Name.Value;
        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RenameGameHandler(actorProvider, gameRepository, unitOfWork);
        var command = new RenameGameCommand(Guid.Empty, "New Game Name");
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.GameIdCannotBeEmpty, result.Errors.First());
        Assert.AreEqual(originalName, game.Name.Value);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }
    [TestMethod]
    public async Task Handle_GameNotFound_ReturnsNotFound()
    {
        //arrange
        var actorProvider = new FakeActorProvider();
        var game = GameTestData.CreateGame();
        var originalName = game.Name.Value;
        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RenameGameHandler(actorProvider, gameRepository, unitOfWork);
        var command = new RenameGameCommand(Guid.NewGuid(), "New Game Name");
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.NotFound, result.Errors.First());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
        Assert.AreEqual(originalName, game.Name.Value);
    }

    [TestMethod]
    public async Task Handle_GetByIdFails_ReturnsError()
    {
        //arrange
        var actorProvider = new FakeActorProvider();
        var gameRepository = new InMemoryGameRepository();
        gameRepository.GetByIdError = Error.Unexpected();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RenameGameHandler(actorProvider, gameRepository, unitOfWork);
        var command = new RenameGameCommand(Guid.NewGuid(), "New Game Name");
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(Error.Unexpected(), result.Errors.First());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_SaveChangesFails_ReturnsError()
    {
        //arrange
        var actorProvider = new FakeActorProvider();
        var game = GameTestData.CreateGame();
        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        unitOfWork.ErrorToReturn = Error.Unexpected();
        var handler = new RenameGameHandler(actorProvider, gameRepository, unitOfWork);
        var command = new RenameGameCommand(game.Id.Value, "New Game Name");
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(Error.Unexpected(), result.Errors.First());
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_EmptyName_ReturnsNameRequired()
    {
        //arrange
        var actorProvider = new FakeActorProvider();
        var game = GameTestData.CreateGame();
        var originalName = game.Name.Value;
        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RenameGameHandler(actorProvider, gameRepository, unitOfWork);
        var command = new RenameGameCommand(game.Id.Value, "");
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.NameRequired, result.Errors.First());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
        Assert.AreEqual(originalName, game.Name.Value);
    }

    [TestMethod]
    public async Task Handle_NameTakenByOtherGame_ReturnsNameAlreadyTaken()
    {
        //arrange
        var actorProvider = new FakeActorProvider();
        var game = GameTestData.CreateGame();
        var otherGame = GameTestData.CreateGame("other Game");
        var gameRepository = new InMemoryGameRepository([game, otherGame]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RenameGameHandler(actorProvider, gameRepository, unitOfWork);
        var command = new RenameGameCommand(game.Id.Value, otherGame.Name.Value);
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.NameAlreadyTaken, result.Errors.First());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_OnlyCasingChanged_RenamesGame()
    {
        //arrange
        var actorProvider = new FakeActorProvider();
        var game = GameTestData.CreateGame();
        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RenameGameHandler(actorProvider, gameRepository, unitOfWork);
        var newName = game.Name.Value.ToUpper();
        var command = new RenameGameCommand(game.Id.Value, newName);
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsFalse(result.IsError);
        Assert.AreEqual(newName, game.Name.Value);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_SameName_ReturnsNameUnchanged()
    {
        //arrange
        var actorProvider = new FakeActorProvider();
        var game = GameTestData.CreateGame();
        var originalName = game.Name.Value;
        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RenameGameHandler(actorProvider, gameRepository, unitOfWork);
        var command = new RenameGameCommand(game.Id.Value, originalName);
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.GameNameUnchanged, result.Errors.First());
        Assert.AreEqual(originalName, game.Name.Value);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_IsNameTakenFails_ReturnsError()
    {
        //arrange
        var actorProvider = new FakeActorProvider();
        var game = GameTestData.CreateGame();
        var originalName = game.Name.Value;
        var gameRepository = new InMemoryGameRepository([game]);
        gameRepository.IsNameTakenError = Error.Unexpected();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RenameGameHandler(actorProvider, gameRepository, unitOfWork);
        var command = new RenameGameCommand(game.Id.Value, "NewName");
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(Error.Unexpected(), result.Errors.First());
        Assert.AreEqual(originalName, game.Name.Value);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ValidName_RenamesGameAndSavesOnce()
    {
        //arrange
        var actorProvider = new FakeActorProvider();
        var game = GameTestData.CreateGame();
        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RenameGameHandler(actorProvider, gameRepository, unitOfWork);
        var newName = "NewName";
        var command = new RenameGameCommand(game.Id.Value, newName);
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsFalse(result.IsError);
        Assert.AreEqual(newName, game.Name.Value);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
        Assert.AreEqual(Result.Success, result);
    }
}