using ErrorOr;
using LanPlanner.Application.Features.Games.RenameGameMode;
using LanPlanner.Application.Tests.Fakes;
using LanPlanner.Application.Tests.TestData;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.FeaturesTests.GamesTests;

[TestClass]
public class RenameGameModeHandlerTests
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
        var originalGameMode = game.GameModes.First(g => g.IsDefault == false);
        var originalGameModeName = originalGameMode.Name;
        var originalGameModeId = originalGameMode.Id;

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RenameGameModeHandler(actorProvider, gameRepository, unitOfWork);
        var command = new RenameGameModeCommand(game.Id.Value, originalGameModeId.Value, "New Second Game Name");
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotAuthenticated, result.Errors.First());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
        Assert.AreEqual(originalGameModeName, originalGameMode.Name);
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
        var originalGameMode = game.GameModes.First(g => g.IsDefault == false);
        var originalGameModeName = originalGameMode.Name;
        var originalGameModeId = originalGameMode.Id;

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RenameGameModeHandler(actorProvider, gameRepository, unitOfWork);
        var command = new RenameGameModeCommand(game.Id.Value, originalGameModeId.Value, "New Second Game Name");
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotRegistered, result.Errors.First());
        Assert.AreEqual(originalGameModeName, originalGameMode.Name);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_EmptyGameId_ReturnsGameIdCannotBeEmpty()
    {
        //arrange
        var actorProvider = new FakeActorProvider();

        var game = GameTestData.CreateGameWithMode();
        var originalGameMode = game.GameModes.First(g => g.IsDefault == false);
        var originalGameModeName = originalGameMode.Name;
        var originalGameModeId = originalGameMode.Id;

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RenameGameModeHandler(actorProvider, gameRepository, unitOfWork);
        var command = new RenameGameModeCommand(Guid.Empty, originalGameModeId.Value, "New Second Game Name");
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.GameIdCannotBeEmpty, result.Errors.First());
        Assert.AreEqual(originalGameModeName, originalGameMode.Name);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }
    [TestMethod]
    public async Task Handle_GameNotFound_ReturnsNotFound()
    {
        //arrange
        var actorProvider = new FakeActorProvider();

        var game = GameTestData.CreateGameWithMode();
        var originalGameMode = game.GameModes.First(g => g.IsDefault == false);
        var originalGameModeName = originalGameMode.Name;
        var originalGameModeId = originalGameMode.Id;

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RenameGameModeHandler(actorProvider, gameRepository, unitOfWork);
        var command = new RenameGameModeCommand(Guid.NewGuid(), originalGameModeId.Value, "New Second Game Name");
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.NotFound, result.Errors.First());
        Assert.AreEqual(originalGameModeName, originalGameMode.Name);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_GetByIdFails_ReturnsError()
    {
        //arrange
        var actorProvider = new FakeActorProvider();

        var game = GameTestData.CreateGameWithMode();
        var originalGameMode = game.GameModes.First(g => g.IsDefault == false);
        var originalGameModeName = originalGameMode.Name;
        var originalGameModeId = originalGameMode.Id;

        var gameRepository = new InMemoryGameRepository([game]);
        gameRepository.GetByIdError = Error.Unexpected();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RenameGameModeHandler(actorProvider, gameRepository, unitOfWork);
        var command = new RenameGameModeCommand(game.Id.Value, originalGameModeId.Value, "New Second Game Name");
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(Error.Unexpected(), result.Errors.First());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
        Assert.AreEqual(originalGameModeName, originalGameMode.Name);
    }

    [TestMethod]
    public async Task Handle_SaveChangesFails_ReturnsError()
    {
        //arrange
        var actorProvider = new FakeActorProvider();

        var game = GameTestData.CreateGameWithMode();
        var originalGameMode = game.GameModes.First(g => g.IsDefault == false);
        var originalGameModeName = originalGameMode.Name;
        var originalGameModeId = originalGameMode.Id;

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        unitOfWork.ErrorToReturn = Error.Unexpected();
        var handler = new RenameGameModeHandler(actorProvider, gameRepository, unitOfWork);
        var command = new RenameGameModeCommand(game.Id.Value, originalGameModeId.Value, "New Second Game Name");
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
        var originalGameMode = game.GameModes.First(g => g.IsDefault == false);
        var originalGameModeName = originalGameMode.Name;

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RenameGameModeHandler(actorProvider, gameRepository, unitOfWork);
        var command = new RenameGameModeCommand(game.Id.Value, Guid.Empty, "New Second Game Name");
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.GameModeIdCannotBeEmpty, result.Errors.First());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
        Assert.AreEqual(originalGameModeName, originalGameMode.Name);
    }

    [TestMethod]
    public async Task Handle_GameModeNotFound_ReturnsGameModeNotFound()
    {
        //arrange
        var actorProvider = new FakeActorProvider();

        var game = GameTestData.CreateGameWithMode();
        var originalGameMode = game.GameModes.First(g => g.IsDefault == false);
        var originalGameModeName = originalGameMode.Name;
        var originalGameModeId = originalGameMode.Id;

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RenameGameModeHandler(actorProvider, gameRepository, unitOfWork);
        var command = new RenameGameModeCommand(game.Id.Value, Guid.NewGuid(), "New Second Game Name");
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.GameModeNotFound, result.Errors.First());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
        Assert.AreEqual(originalGameModeName, originalGameMode.Name);
    }

    [TestMethod]
    public async Task Handle_DefaultMode_ReturnsDefaultModeCannotBeRenamed()
    {
        //arrange
        var actorProvider = new FakeActorProvider();

        var game = GameTestData.CreateGameWithMode();
        var originalGameMode = game.GameModes.First(g => g.IsDefault);
        var originalGameModeName = originalGameMode.Name;
        var originalGameModeId = originalGameMode.Id;

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RenameGameModeHandler(actorProvider, gameRepository, unitOfWork);
        var command = new RenameGameModeCommand(game.Id.Value, originalGameModeId.Value, "New Second Game Name");
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.DefaultModeCannotBeRenamed, result.Errors.First());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
        Assert.AreEqual(originalGameModeName, originalGameMode.Name);
    }

    [TestMethod]
    public async Task Handle_ModeNameTaken_ReturnsModeNameAlreadyTaken()
    {
        //arrange
        var actorProvider = new FakeActorProvider();

        var game = GameTestData.CreateGameWithMode();
        var originalGameMode = game.GameModes.First(g => g.IsDefault == false);
        var originalGameModeName = originalGameMode.Name;
        var originalGameModeId = originalGameMode.Id;

        var additionalGameModeName = GameModeName.Create("additional Mode").Value;
        var additionalGameModeMaxPlayers = MaxPlayers.Create(5).Value;
        var additionalGameModeId = game.AddMode(additionalGameModeName, additionalGameModeMaxPlayers).Value;
        var additionalGameMode = game.GameModes.First(g => g.Id == additionalGameModeId);

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RenameGameModeHandler(actorProvider, gameRepository, unitOfWork);
        var command = new RenameGameModeCommand(game.Id.Value, originalGameModeId.Value, additionalGameModeName.Value);
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.GameModeNameAlreadyTaken, result.Errors.First());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
        Assert.AreEqual(originalGameModeName, originalGameMode.Name);
        Assert.AreEqual(additionalGameModeName, additionalGameMode.Name);
    }

    [TestMethod]
    public async Task Handle_SameModeName_ReturnsModeNameUnchanged()
    {
        //arrange
        var actorProvider = new FakeActorProvider();
        var game = GameTestData.CreateGameWithMode();
        var originalGameMode = game.GameModes.First(g => g.IsDefault == false);
        var originalGameModeName = originalGameMode.Name;
        var originalGameModeId = originalGameMode.Id;
        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RenameGameModeHandler(actorProvider, gameRepository, unitOfWork);
        var command = new RenameGameModeCommand(game.Id.Value, originalGameModeId.Value, originalGameModeName.Value);
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.GameModeNameUnchanged, result.Errors.First());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
        Assert.AreEqual(originalGameModeName, originalGameMode.Name);
    }

    [TestMethod]
    public async Task Handle_ValidName_RenamesModeAndSavesOnce()
    {
        //arrange
        var actorProvider = new FakeActorProvider();

        var game = GameTestData.CreateGameWithMode();
        var modeToRename = game.GameModes.Last();

        var newName = "New Mode Name";
        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RenameGameModeHandler(actorProvider, gameRepository, unitOfWork);
        var command = new RenameGameModeCommand(game.Id.Value, modeToRename.Id.Value, newName);
        //act
        var result = await handler.Handle(command);

        //assert
        Assert.IsFalse(result.IsError);
        Assert.AreEqual(newName, modeToRename.Name.Value);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }
}
