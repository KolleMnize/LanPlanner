using ErrorOr;
using LanPlanner.Application.Actors;
using LanPlanner.Application.Features.Games.RemoveGameMode;
using LanPlanner.Application.Tests.Fakes;
using LanPlanner.Application.Tests.TestData;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.FeaturesTests.GamesTests;

[TestClass]
public class RemoveGameModeHandlerTests
{
    [TestMethod]
    public async Task Handle_ActorNotAuthenticated_ReturnsActorNotAuthenticated()
    {
        // Arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = UserErrors.ActorNotAuthenticated,
        };

        var game = GameTestData.CreateGameWithMode();
        var originalGameMode = game.GameModes.First(g => g.IsDefault == false);
        var originalGameModeId = originalGameMode.Id;

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var command = new RemoveGameModeCommand(game.Id.Value, originalGameModeId.Value);
        var handler = new RemoveGameModeHandler(actorProvider, gameRepository, unitOfWork);
        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotAuthenticated, result.Errors.First());
        Assert.IsTrue(game.GameModes.Any(g => g.Id == originalGameModeId));
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ActorNotRegistered_ReturnsActorNotRegistered()
    {
        // Arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = UserErrors.ActorNotRegistered,
        };

        var game = GameTestData.CreateGameWithMode();
        var originalGameMode = game.GameModes.First(g => g.IsDefault == false);
        var originalGameModeId = originalGameMode.Id;

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var command = new RemoveGameModeCommand(game.Id.Value, originalGameModeId.Value);
        var handler = new RemoveGameModeHandler(actorProvider, gameRepository, unitOfWork);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotRegistered, result.Errors.First());
        Assert.IsTrue(game.GameModes.Any(g => g.Id == originalGameModeId));
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ActorNotAdmin_ReturnsActorNotAdmin()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();

        var game = GameTestData.CreateGameWithMode();
        var originalGameMode = game.GameModes.First(g => g.IsDefault == false);
        var originalGameModeId = originalGameMode.Id;

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var command = new RemoveGameModeCommand(game.Id.Value, originalGameModeId.Value);
        var handler = new RemoveGameModeHandler(actorProvider, gameRepository, unitOfWork);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotAdmin, result.Errors.First());
        Assert.IsTrue(game.GameModes.Any(g => g.Id == originalGameModeId));
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_EmptyGameId_ReturnsGameIdCannotBeEmpty()
    {
        // Arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = new Actor(UserId.New(), IsAdmin: true)
        };

        var game = GameTestData.CreateGameWithMode();
        var originalGameMode = game.GameModes.First(g => g.IsDefault == false);
        var originalGameModeId = originalGameMode.Id;

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var command = new RemoveGameModeCommand(Guid.Empty, originalGameModeId.Value);
        var handler = new RemoveGameModeHandler(actorProvider, gameRepository, unitOfWork);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.GameIdCannotBeEmpty, result.Errors.First());
        Assert.IsTrue(game.GameModes.Any(g => g.Id == originalGameModeId));
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_GameNotFound_ReturnsNotFound()
    {
        // Arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = new Actor(UserId.New(), IsAdmin: true)
        };

        var game = GameTestData.CreateGameWithMode();
        var originalGameMode = game.GameModes.First(g => g.IsDefault == false);
        var originalGameModeId = originalGameMode.Id;

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var command = new RemoveGameModeCommand(Guid.NewGuid(), originalGameModeId.Value);
        var handler = new RemoveGameModeHandler(actorProvider, gameRepository, unitOfWork);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.NotFound, result.Errors.First());
        Assert.IsTrue(game.GameModes.Any(g => g.Id == originalGameModeId));
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_GetByIdFails_ReturnsError()
    {
        // Arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = new Actor(UserId.New(), IsAdmin: true),
        };

        var game = GameTestData.CreateGameWithMode();
        var originalGameMode = game.GameModes.First(g => g.IsDefault == false);
        var originalGameModeId = originalGameMode.Id;

        var gameRepository = new InMemoryGameRepository([game]);
        gameRepository.GetByIdError = Error.Unexpected();
        var unitOfWork = new FakeUnitOfWork();
        var command = new RemoveGameModeCommand(game.Id.Value, originalGameModeId.Value);
        var handler = new RemoveGameModeHandler(actorProvider, gameRepository, unitOfWork);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(Error.Unexpected(), result.Errors.First());
        Assert.IsTrue(game.GameModes.Any(g => g.Id == originalGameModeId));
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_SaveChangesFails_ReturnsError()
    {
        // Arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = new Actor(UserId.New(), IsAdmin: true),
        };

        var game = GameTestData.CreateGameWithMode();
        var originalGameMode = game.GameModes.First(g => g.IsDefault == false);
        var originalGameModeId = originalGameMode.Id;

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        unitOfWork.ErrorToReturn = Error.Unexpected();
        var command = new RemoveGameModeCommand(game.Id.Value, originalGameModeId.Value);
        var handler = new RemoveGameModeHandler(actorProvider, gameRepository, unitOfWork);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(Error.Unexpected(), result.Errors.First());
        Assert.IsFalse(game.GameModes.Any(g => g.Id == originalGameModeId));
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_EmptyGameModeId_ReturnsGameModeIdCannotBeEmpty()
    {
        // Arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = new Actor(UserId.New(), IsAdmin: true),
        };

        var game = GameTestData.CreateGameWithMode();
        var originalGameMode = game.GameModes.First(g => g.IsDefault == false);
        var originalGameModeId = originalGameMode.Id;

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var command = new RemoveGameModeCommand(game.Id.Value, Guid.Empty);
        var handler = new RemoveGameModeHandler(actorProvider, gameRepository, unitOfWork);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.GameModeIdCannotBeEmpty, result.Errors.First());
        Assert.IsTrue(game.GameModes.Any(g => g.Id == originalGameModeId));
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_GameModeNotFound_ReturnsGameModeNotFound()
    {
        // Arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = new Actor(UserId.New(), IsAdmin: true),
        };

        var game = GameTestData.CreateGameWithMode();
        var defaultGameMode = game.GameModes.First(g => g.IsDefault);
        var defaultGameModeId = defaultGameMode.Id;
        var nonExistentGameModeId = Guid.NewGuid();

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var command = new RemoveGameModeCommand(game.Id.Value, nonExistentGameModeId);
        var handler = new RemoveGameModeHandler(actorProvider, gameRepository, unitOfWork);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.GameModeNotFound, result.Errors.First());
        Assert.IsTrue(game.GameModes.Any(g => g.Id == defaultGameModeId));
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_DefaultMode_ReturnsDefaultModeCannotBeRemoved()
    {
        // Arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = new Actor(UserId.New(), IsAdmin: true),
        };

        var game = GameTestData.CreateGameWithMode();
        var defaultGameMode = game.GameModes.First(g => g.IsDefault);
        var defaultGameModeId = defaultGameMode.Id;

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var command = new RemoveGameModeCommand(game.Id.Value, defaultGameModeId.Value);
        var handler = new RemoveGameModeHandler(actorProvider, gameRepository, unitOfWork);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.DefaultModeCannotBeRemoved, result.Errors.First());
        Assert.IsTrue(game.GameModes.Any(g => g.Id == defaultGameModeId));
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ValidMode_RemovesModeAndSavesOnce()
    {
        // Arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = new Actor(UserId.New(), IsAdmin: true),
        };

        var game = GameTestData.CreateGameWithMode();
        var validGameMode = game.GameModes.First(g => g.IsDefault == false);
        var validGameModeId = validGameMode.Id;

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var command = new RemoveGameModeCommand(game.Id.Value, validGameModeId.Value);
        var handler = new RemoveGameModeHandler(actorProvider, gameRepository, unitOfWork);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.IsFalse(result.IsError);
        Assert.IsFalse(game.GameModes.Any(g => g.Id == validGameModeId));
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }
}