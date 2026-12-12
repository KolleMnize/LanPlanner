using ErrorOr;
using LanPlanner.Application.Actors;
using LanPlanner.Application.Features.Games.DeleteGame;
using LanPlanner.Application.Tests.Fakes;
using LanPlanner.Application.Tests.TestData;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.Games.Events;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.FeaturesTests.GamesTests;

[TestClass]
public class DeleteGameHandlerTests
{
    [TestMethod]
    public async Task Handle_ActorNotAuthenticated_ReturnsActorNotAuthenticated()
    {
        // Arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = UserErrors.ActorNotAuthenticated,
        };

        var game = GameTestData.CreateGame();

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var command = new DeleteGameCommand(game.Id.Value);
        var handler = new DeleteGameHandler(actorProvider, gameRepository, unitOfWork);
        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotAuthenticated, result.Errors.First());
        Assert.IsTrue(gameRepository.Games.Any(g => g.Id == game.Id));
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

        var game = GameTestData.CreateGame();

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var command = new DeleteGameCommand(game.Id.Value);
        var handler = new DeleteGameHandler(actorProvider, gameRepository, unitOfWork);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotRegistered, result.Errors.First());
        Assert.IsTrue(gameRepository.Games.Any(g => g.Id == game.Id));
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ActorNotAdmin_ReturnsActorNotAdmin()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();

        var game = GameTestData.CreateGame();

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var command = new DeleteGameCommand(game.Id.Value);
        var handler = new DeleteGameHandler(actorProvider, gameRepository, unitOfWork);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotAdmin, result.Errors.First());
        Assert.IsTrue(gameRepository.Games.Any(g => g.Id == game.Id));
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

        var game = GameTestData.CreateGame();

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var command = new DeleteGameCommand(Guid.Empty);
        var handler = new DeleteGameHandler(actorProvider, gameRepository, unitOfWork);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.GameIdCannotBeEmpty, result.Errors.First());
        Assert.IsTrue(gameRepository.Games.Any(g => g.Id == game.Id));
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

        var game = GameTestData.CreateGame();

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var command = new DeleteGameCommand(Guid.NewGuid());
        var handler = new DeleteGameHandler(actorProvider, gameRepository, unitOfWork);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(GameErrors.NotFound, result.Errors.First());
        Assert.IsTrue(gameRepository.Games.Any(g => g.Id == game.Id));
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

        var game = GameTestData.CreateGame();

        var gameRepository = new InMemoryGameRepository([game]);
        gameRepository.GetByIdError = Error.Unexpected();
        var unitOfWork = new FakeUnitOfWork();
        var command = new DeleteGameCommand(game.Id.Value);
        var handler = new DeleteGameHandler(actorProvider, gameRepository, unitOfWork);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(Error.Unexpected(), result.Errors.First());
        Assert.IsTrue(gameRepository.Games.Any(g => g.Id == game.Id));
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

        var game = GameTestData.CreateGame();

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        unitOfWork.ErrorToReturn = Error.Unexpected();
        var command = new DeleteGameCommand(game.Id.Value);
        var handler = new DeleteGameHandler(actorProvider, gameRepository, unitOfWork);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(Error.Unexpected(), result.Errors.First());
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
        Assert.IsFalse(gameRepository.Games.Any(g => g.Id == game.Id));
    }

    [TestMethod]
    public async Task Handle_RemoveFails_ReturnsError()
    {
        // Arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = new Actor(UserId.New(), IsAdmin: true),
        };

        var game = GameTestData.CreateGame();

        var gameRepository = new InMemoryGameRepository([game]);
        gameRepository.RemoveError = Error.Unexpected();
        var unitOfWork = new FakeUnitOfWork();
        var command = new DeleteGameCommand(game.Id.Value);
        var handler = new DeleteGameHandler(actorProvider, gameRepository, unitOfWork);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(Error.Unexpected(), result.Errors.First());
        Assert.IsTrue(gameRepository.Games.Any(g => g.Id == game.Id));
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ValidGame_RemovesGameFromRepository()
    {
        // Arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = new Actor(UserId.New(), IsAdmin: true),
        };

        var game = GameTestData.CreateGame();

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var command = new DeleteGameCommand(game.Id.Value);
        var handler = new DeleteGameHandler(actorProvider, gameRepository, unitOfWork);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.IsFalse(result.IsError);
        Assert.IsFalse(gameRepository.Games.Any(g => g.Id == game.Id));
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ValidGame_SavesOnce()
    {
        // Arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = new Actor(UserId.New(), IsAdmin: true),
        };

        var game = GameTestData.CreateGame();

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var command = new DeleteGameCommand(game.Id.Value);
        var handler = new DeleteGameHandler(actorProvider, gameRepository, unitOfWork);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.IsFalse(result.IsError);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ValidGame_RaisesGameDeleted()
    {
        // Arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = new Actor(UserId.New(), IsAdmin: true),
        };

        var game = GameTestData.CreateGame();

        var gameRepository = new InMemoryGameRepository([game]);
        var unitOfWork = new FakeUnitOfWork();
        var command = new DeleteGameCommand(game.Id.Value);
        var handler = new DeleteGameHandler(actorProvider, gameRepository, unitOfWork);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.IsFalse(result.IsError);
        Assert.IsTrue(game.DomainEvents.Any(e => e is GameDeleted deletedEvent && deletedEvent.GameId == game.Id));
    }
}
