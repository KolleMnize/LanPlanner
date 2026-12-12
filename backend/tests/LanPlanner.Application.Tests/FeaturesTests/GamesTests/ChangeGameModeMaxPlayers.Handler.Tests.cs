using ErrorOr;
using LanPlanner.Application.Features.Games.ChangeGameModeMaxPlayers;
using LanPlanner.Application.Tests.Fakes;
using LanPlanner.Application.Tests.TestData;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.FeaturesTests.GamesTests;

[TestClass]
public class ChangeGameModeMaxPlayersHandlerTests
{
    [TestMethod]
    public async Task Handle_ActorNotAuthenticated_ReturnsActorNotAuthenticated()
    {
        //arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = UserErrors.ActorNotAuthenticated,
        };

        var game = GameTestData.CreateGameWithMode();
        var gameMode = game.GameModes.First(g => g.IsDefault == false);
        var gameModeId = gameMode.Id;
        var originalMaxPlayers = gameMode.MaxPlayers;


        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ChangeGameModeMaxPlayersHandler(actorProvider, gameRepository, unitOfWork);
        var command = new ChangeGameModeMaxPlayersCommand(game.Id.Value, gameModeId.Value, 10);
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotAuthenticated, result.Errors.First());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
        Assert.AreEqual(originalMaxPlayers, gameMode.MaxPlayers);
    }
    [TestMethod]
    public async Task Handle_ActorNotRegistered_ReturnsActorNotRegistered()
    {
        //arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = UserErrors.ActorNotRegistered,
        };

        var game = GameTestData.CreateGameWithMode();
        var gameMode = game.GameModes.First(g => g.IsDefault == false);
        var gameModeId = gameMode.Id;
        var originalMaxPlayers = gameMode.MaxPlayers;

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ChangeGameModeMaxPlayersHandler(actorProvider, gameRepository, unitOfWork);
        var command = new ChangeGameModeMaxPlayersCommand(game.Id.Value, gameModeId.Value, 10);
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotRegistered, result.Errors.First());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
        Assert.AreEqual(originalMaxPlayers, gameMode.MaxPlayers);
    }

    [TestMethod]
    public async Task Handle_EmptyGameId_ReturnsGameIdCannotBeEmpty()
    {
        //arrange
        var actorProvider = new FakeActorProvider();

        var game = GameTestData.CreateGameWithMode();
        var gameMode = game.GameModes.First(g => g.IsDefault == false);
        var gameModeId = gameMode.Id;
        var originalMaxPlayers = gameMode.MaxPlayers;

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ChangeGameModeMaxPlayersHandler(actorProvider, gameRepository, unitOfWork);
        var command = new ChangeGameModeMaxPlayersCommand(Guid.Empty, gameModeId.Value, 10);
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.GameIdCannotBeEmpty, result.Errors.First());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
        Assert.AreEqual(originalMaxPlayers, gameMode.MaxPlayers);
    }
    [TestMethod]
    public async Task Handle_GameNotFound_ReturnsNotFound()
    {
        //arrange
        var actorProvider = new FakeActorProvider();

        var game = GameTestData.CreateGameWithMode();
        var gameMode = game.GameModes.First(g => g.IsDefault == false);
        var originalMaxPlayers = gameMode.MaxPlayers;
        var gameModeId = gameMode.Id;

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ChangeGameModeMaxPlayersHandler(actorProvider, gameRepository, unitOfWork);
        var command = new ChangeGameModeMaxPlayersCommand(Guid.NewGuid(), gameModeId.Value, 10);
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.NotFound, result.Errors.First());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
        Assert.AreEqual(originalMaxPlayers, gameMode.MaxPlayers);
    }

    [TestMethod]
    public async Task Handle_GetByIdFails_ReturnsError()
    {
        //arrange
        var actorProvider = new FakeActorProvider();

        var game = GameTestData.CreateGameWithMode();
        var gameMode = game.GameModes.First(g => g.IsDefault == false);
        var gameModeId = gameMode.Id;
        var originalMaxPlayers = gameMode.MaxPlayers;

        var gameRepository = new InMemoryGameRepository([game]);
        gameRepository.GetByIdError = Error.Unexpected();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ChangeGameModeMaxPlayersHandler(actorProvider, gameRepository, unitOfWork);
        var command = new ChangeGameModeMaxPlayersCommand(game.Id.Value, gameModeId.Value, 10);
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(Error.Unexpected(), result.Errors.First());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
        Assert.AreEqual(originalMaxPlayers, gameMode.MaxPlayers);
    }

    [TestMethod]
    public async Task Handle_SaveChangesFails_ReturnsError()
    {
        //arrange
        var actorProvider = new FakeActorProvider();

        var game = GameTestData.CreateGameWithMode();
        var gameMode = game.GameModes.First(g => g.IsDefault == false);
        var gameModeId = gameMode.Id;

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        unitOfWork.ErrorToReturn = Error.Unexpected();
        var handler = new ChangeGameModeMaxPlayersHandler(actorProvider, gameRepository, unitOfWork);
        var command = new ChangeGameModeMaxPlayersCommand(game.Id.Value, gameModeId.Value, 10);
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(Error.Unexpected(), result.Errors.First());
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_EmptyGameModeId_ReturnsGameModeIdCannotBeEmpty()
    {
        //arrange
        var actorProvider = new FakeActorProvider();

        var game = GameTestData.CreateGameWithMode();
        var gameMode = game.GameModes.First(g => g.IsDefault == false);
        var originalMaxPlayers = gameMode.MaxPlayers;

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ChangeGameModeMaxPlayersHandler(actorProvider, gameRepository, unitOfWork);
        var command = new ChangeGameModeMaxPlayersCommand(game.Id.Value, Guid.Empty, 10);
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.GameModeIdCannotBeEmpty, result.Errors.First());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
        Assert.AreEqual(originalMaxPlayers, gameMode.MaxPlayers);
    }

    [TestMethod]
    public async Task Handle_GameModeNotFound_ReturnsGameModeNotFound()
    {
        //arrange
        var actorProvider = new FakeActorProvider();

        var game = GameTestData.CreateGameWithMode();
        var gameMode = game.GameModes.First(g => g.IsDefault == false);
        var originalMaxPlayers = gameMode.MaxPlayers;

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ChangeGameModeMaxPlayersHandler(actorProvider, gameRepository, unitOfWork);
        var command = new ChangeGameModeMaxPlayersCommand(game.Id.Value, Guid.NewGuid(), 10);
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.GameModeNotFound, result.Errors.First());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
        Assert.AreEqual(originalMaxPlayers, gameMode.MaxPlayers);
    }

    [TestMethod]
    public async Task Handle_InvalidMaxPlayers_ReturnsMaxPlayersInvalid()
    {
        //arrange
        var actorProvider = new FakeActorProvider();

        var game = GameTestData.CreateGameWithMode();
        var gameMode = game.GameModes.First(g => g.IsDefault == false);
        var gameModeId = gameMode.Id;
        var originalMaxPlayers = gameMode.MaxPlayers;

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ChangeGameModeMaxPlayersHandler(actorProvider, gameRepository, unitOfWork);
        var command = new ChangeGameModeMaxPlayersCommand(game.Id.Value, gameModeId.Value, -1);
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.MaxPlayersInvalid, result.Errors.First());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
        Assert.AreEqual(originalMaxPlayers, gameMode.MaxPlayers);
    }

    [TestMethod]
    public async Task Handle_SameMaxPlayers_ReturnsMaxPlayersUnchanged()
    {
        //arrange
        var actorProvider = new FakeActorProvider();

        var game = GameTestData.CreateGameWithMode();
        var gameMode = game.GameModes.First(g => g.IsDefault == false);
        var gameModeId = gameMode.Id;
        var originalMaxPlayers = gameMode.MaxPlayers;

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ChangeGameModeMaxPlayersHandler(actorProvider, gameRepository, unitOfWork);
        var command = new ChangeGameModeMaxPlayersCommand(game.Id.Value, gameModeId.Value, gameMode.MaxPlayers.Value);
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.GameModeMaxPlayersUnchanged, result.Errors.First());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
        Assert.AreEqual(originalMaxPlayers, gameMode.MaxPlayers);
    }

    [TestMethod]
    public async Task Handle_ValidMaxPlayers_ChangesMaxPlayersAndSavesOnce()
    {
        //arrange
        var actorProvider = new FakeActorProvider();

        var game = GameTestData.CreateGameWithMode();
        var gameMode = game.GameModes.First(g => g.IsDefault == false);
        var gameModeId = gameMode.Id;
        var originalMaxPlayers = gameMode.MaxPlayers;

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new ChangeGameModeMaxPlayersHandler(actorProvider, gameRepository, unitOfWork);
        var newMaxPlayers = gameMode.MaxPlayers.Value + 1;
        var command = new ChangeGameModeMaxPlayersCommand(game.Id.Value, gameModeId.Value, newMaxPlayers);
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsFalse(result.IsError);
        Assert.AreEqual(newMaxPlayers, game.GameModes.First(g => g.Id.Value == gameModeId.Value).MaxPlayers.Value);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }
}