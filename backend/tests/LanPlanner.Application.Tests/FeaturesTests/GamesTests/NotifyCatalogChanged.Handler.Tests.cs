using LanPlanner.Application.Features.Games;
using LanPlanner.Application.Tests.Fakes;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.Games.Events;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.FeaturesTests.GamesTests;

[TestClass]
public class NotifyCatalogChangedHandlerTests
{
    [TestMethod]
    public void Handle_GameCreated_SendsCatalogChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyCatalogChangedHandler(notifier);
        var domainEvent = new GameCreated(GameId.New(), GameName.Create("Game Name").Value);
        var ct = CancellationToken.None;

        // Act
        handler.Handle(domainEvent, ct).Wait();

        // Assert
        Assert.AreEqual(1, notifier.CatalogChangedCalls);
    }

    [TestMethod]
    public void Handle_GameRenamed_SendsCatalogChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyCatalogChangedHandler(notifier);
        var domainEvent = new GameRenamed(GameId.New(), "New Game Name");
        var ct = CancellationToken.None;

        // Act
        handler.Handle(domainEvent, ct).Wait();

        // Assert
        Assert.AreEqual(1, notifier.CatalogChangedCalls);
    }

    [TestMethod]
    public void Handle_GameDeleted_SendsCatalogChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyCatalogChangedHandler(notifier);
        var domainEvent = new GameDeleted(GameId.New());
        var ct = CancellationToken.None;

        // Act
        handler.Handle(domainEvent, ct).Wait();

        // Assert
        Assert.AreEqual(1, notifier.CatalogChangedCalls);
    }

    [TestMethod]
    public void Handle_GameModeAdded_SendsCatalogChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyCatalogChangedHandler(notifier);
        var domainEvent = new GameModeAdded(GameId.New(), GameModeId.Create(Guid.NewGuid()).Value, "Game Mode Name", 5);
        var ct = CancellationToken.None;

        // Act
        handler.Handle(domainEvent, ct).Wait();

        // Assert
        Assert.AreEqual(1, notifier.CatalogChangedCalls);
    }

    [TestMethod]
    public void Handle_GameModeRenamed_SendsCatalogChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyCatalogChangedHandler(notifier);
        var domainEvent = new GameModeRenamed(GameId.New(), GameModeId.Create(Guid.NewGuid()).Value, "New Game Mode Name");
        var ct = CancellationToken.None;

        // Act
        handler.Handle(domainEvent, ct).Wait();

        // Assert
        Assert.AreEqual(1, notifier.CatalogChangedCalls);
    }

    [TestMethod]
    public void Handle_GameModeMaxPlayersChanged_SendsCatalogChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyCatalogChangedHandler(notifier);
        var domainEvent = new GameModeMaxPlayersChanged(GameId.New(), GameModeId.Create(Guid.NewGuid()).Value, 10);
        var ct = CancellationToken.None;

        // Act
        handler.Handle(domainEvent, ct).Wait();

        // Assert
        Assert.AreEqual(1, notifier.CatalogChangedCalls);
    }

    [TestMethod]
    public void Handle_GameModeRemoved_SendsCatalogChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyCatalogChangedHandler(notifier);
        var domainEvent = new GameModeRemoved(GameId.New(), GameModeId.Create(Guid.NewGuid()).Value);
        var ct = CancellationToken.None;

        // Act
        handler.Handle(domainEvent, ct).Wait();

        // Assert
        Assert.AreEqual(1, notifier.CatalogChangedCalls);
    }

    [TestMethod]
    public void Handle_GameRated_SendsCatalogChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyCatalogChangedHandler(notifier);
        var domainEvent = new GameRated(GameId.New(), UserId.New(), 5);
        var ct = CancellationToken.None;

        // Act
        handler.Handle(domainEvent, ct).Wait();

        // Assert
        Assert.AreEqual(1, notifier.CatalogChangedCalls);
    }

    [TestMethod]
    public void Handle_GameRatingChanged_SendsCatalogChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyCatalogChangedHandler(notifier);
        var domainEvent = new GameRatingChanged(GameId.New(), UserId.New(), 5);
        var ct = CancellationToken.None;

        // Act
        handler.Handle(domainEvent, ct).Wait();

        // Assert
        Assert.AreEqual(1, notifier.CatalogChangedCalls);
    }

    [TestMethod]
    public void Handle_GameRatingRemoved_SendsCatalogChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyCatalogChangedHandler(notifier);
        var domainEvent = new GameRatingRemoved(GameId.New(), UserId.New());
        var ct = CancellationToken.None;

        // Act
        handler.Handle(domainEvent, ct).Wait();

        // Assert
        Assert.AreEqual(1, notifier.CatalogChangedCalls);
    }

    [TestMethod]
    public void Handle_GameOwnershipReported_SendsCatalogChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyCatalogChangedHandler(notifier);
        var domainEvent = new GameOwnershipReported(GameId.New(), UserId.New());
        var ct = CancellationToken.None;

        // Act
        handler.Handle(domainEvent, ct).Wait();

        // Assert
        Assert.AreEqual(1, notifier.CatalogChangedCalls);
    }

    [TestMethod]
    public void Handle_GameOwnershipWithdrawn_SendsCatalogChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyCatalogChangedHandler(notifier);
        var domainEvent = new GameOwnershipWithdrawn(GameId.New(), UserId.New());
        var ct = CancellationToken.None;

        // Act
        handler.Handle(domainEvent, ct).Wait();

        // Assert
        Assert.AreEqual(1, notifier.CatalogChangedCalls);
    }

    [TestMethod]
    public async Task Handle_NotifierThrows_PropagatesException()
    {
        // Arrange
        var notifier = new FakeLiveNotifier { ExceptionToThrow = new InvalidOperationException() };
        var handler = new NotifyCatalogChangedHandler(notifier);
        var domainEvent = new GameCreated(GameId.New(), GameName.Create("Game Name").Value);

        // Act & Assert
        await Assert.ThrowsExactlyAsync<InvalidOperationException>(
            () => handler.Handle(domainEvent, CancellationToken.None));
    }
}
