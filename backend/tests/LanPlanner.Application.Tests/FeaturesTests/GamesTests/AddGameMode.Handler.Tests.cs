using ErrorOr;
using LanPlanner.Application.Features.Games.AddGameMode;
using LanPlanner.Application.Tests.Fakes;
using LanPlanner.Application.Tests.TestData;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.FeaturesTests.GamesTests;

[TestClass]
public class AddGameModeHandlerTests
{
    private const string NewModeName = "Team Deathmatch";
    private const int NewModeMaxPlayers = 8;

    [TestMethod]
    public async Task Handle_ActorNotAuthenticated_ReturnsActorNotAuthenticated()
    {
        //arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = UserErrors.ActorNotAuthenticated,
        };
        var game = GameTestData.CreateGame();
        var gameRepository = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new AddGameModeHandler(actorProvider, gameRepository, unitOfWork);
        var command = new AddGameModeCommand(game.Id.Value, NewModeName, NewModeMaxPlayers);
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotAuthenticated, result.Errors.First());
        Assert.AreEqual(1, game.GameModes.Count);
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
        var gameRepository = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new AddGameModeHandler(actorProvider, gameRepository, unitOfWork);
        var command = new AddGameModeCommand(game.Id.Value, NewModeName, NewModeMaxPlayers);
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotRegistered, result.Errors.First());
        Assert.AreEqual(1, game.GameModes.Count);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_EmptyGameId_ReturnsGameIdCannotBeEmpty()
    {
        //arrange
        var actorProvider = new FakeActorProvider();
        var gameRepository = new InMemoryGameRepository();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new AddGameModeHandler(actorProvider, gameRepository, unitOfWork);
        var command = new AddGameModeCommand(Guid.Empty, NewModeName, NewModeMaxPlayers);
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.GameIdCannotBeEmpty, result.Errors.First());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_GameNotFound_ReturnsNotFound()
    {
        //arrange
        var actorProvider = new FakeActorProvider();
        var gameRepository = new InMemoryGameRepository();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new AddGameModeHandler(actorProvider, gameRepository, unitOfWork);
        var command = new AddGameModeCommand(Guid.NewGuid(), NewModeName, NewModeMaxPlayers);
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.NotFound, result.Errors.First());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_GetByIdFails_ReturnsError()
    {
        //arrange
        var actorProvider = new FakeActorProvider();
        var game = GameTestData.CreateGame();
        var gameRepository = new InMemoryGameRepository(game);
        gameRepository.GetByIdError = Error.Unexpected();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new AddGameModeHandler(actorProvider, gameRepository, unitOfWork);
        var command = new AddGameModeCommand(game.Id.Value, NewModeName, NewModeMaxPlayers);
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(Error.Unexpected(), result.Errors.First());
        Assert.AreEqual(1, game.GameModes.Count);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_SaveChangesFails_ReturnsError()
    {
        //arrange
        var actorProvider = new FakeActorProvider();
        var game = GameTestData.CreateGame();
        var gameRepository = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        unitOfWork.ErrorToReturn = Error.Unexpected();
        var handler = new AddGameModeHandler(actorProvider, gameRepository, unitOfWork);
        var command = new AddGameModeCommand(game.Id.Value, NewModeName, NewModeMaxPlayers);
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(Error.Unexpected(), result.Errors.First());
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_EmptyModeName_ReturnsModeNameRequired()
    {
        //arrange
        var actorProvider = new FakeActorProvider();
        var game = GameTestData.CreateGame();
        var gameRepository = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new AddGameModeHandler(actorProvider, gameRepository, unitOfWork);
        var command = new AddGameModeCommand(game.Id.Value, "", NewModeMaxPlayers);
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.GameModeNameRequired, result.Errors.First());
        Assert.AreEqual(1, game.GameModes.Count);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_InvalidMaxPlayers_ReturnsValidationError()
    {
        //arrange
        var actorProvider = new FakeActorProvider();
        var game = GameTestData.CreateGame();
        var gameRepository = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new AddGameModeHandler(actorProvider, gameRepository, unitOfWork);
        var command = new AddGameModeCommand(game.Id.Value, NewModeName, 0);
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.MaxPlayersInvalid, result.Errors.First());
        Assert.AreEqual(1, game.GameModes.Count);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ModeNameTaken_ReturnsModeNameAlreadyTaken()
    {
        //arrange
        var actorProvider = new FakeActorProvider();
        var game = GameTestData.CreateGame();
        var gameRepository = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new AddGameModeHandler(actorProvider, gameRepository, unitOfWork);
        var takenName = game.GameModes.First().Name.Value;
        var command = new AddGameModeCommand(game.Id.Value, takenName, NewModeMaxPlayers);
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.GameModeNameAlreadyTaken, result.Errors.First());
        Assert.AreEqual(1, game.GameModes.Count);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ValidMode_AddsModeAndReturnsItsId()
    {
        //arrange
        var actorProvider = new FakeActorProvider();
        var game = GameTestData.CreateGame();
        var gameRepository = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new AddGameModeHandler(actorProvider, gameRepository, unitOfWork);
        var command = new AddGameModeCommand(game.Id.Value, NewModeName, NewModeMaxPlayers);
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsFalse(result.IsError);
        Assert.AreEqual(2, game.GameModes.Count);
        var addedMode = game.GameModes.Single(m => m.Id.Value == result.Value.GameModeId);
        Assert.AreEqual(NewModeName, addedMode.Name.Value);
        Assert.AreEqual(NewModeMaxPlayers, addedMode.MaxPlayers.Value);
    }

    [TestMethod]
    public async Task Handle_ValidMode_SavesOnce()
    {
        //arrange
        var actorProvider = new FakeActorProvider();
        var game = GameTestData.CreateGame();
        var gameRepository = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new AddGameModeHandler(actorProvider, gameRepository, unitOfWork);
        var command = new AddGameModeCommand(game.Id.Value, NewModeName, NewModeMaxPlayers);
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsFalse(result.IsError);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }
}
