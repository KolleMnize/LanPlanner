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
    public async Task Handle_GameCreated_SendsCatalogChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyCatalogChangedHandler(notifier);
        var gameId = GameId.New();
        var domainEvent = new GameCreated(gameId, GameName.Create("Game Name").Value);
        var ct = CancellationToken.None;

        // Act
        await handler.Handle(domainEvent, ct);

        // Assert
        CollectionAssert.AreEqual(new[] { gameId }, notifier.CatalogChangedIds.ToArray());
        Assert.AreEqual(0, notifier.LanPartyChangedIds.Count);
    }

    [TestMethod]
    public async Task Handle_GameRenamed_SendsCatalogChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyCatalogChangedHandler(notifier);
        var gameId = GameId.New();
        var domainEvent = new GameRenamed(gameId, "New Game Name");
        var ct = CancellationToken.None;

        // Act
        await handler.Handle(domainEvent, ct);

        // Assert
        CollectionAssert.AreEqual(new[] { gameId }, notifier.CatalogChangedIds.ToArray());
        Assert.AreEqual(0, notifier.LanPartyChangedIds.Count);
    }

    [TestMethod]
    public async Task Handle_GameDeleted_SendsCatalogChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyCatalogChangedHandler(notifier);
        var gameId = GameId.New();
        var domainEvent = new GameDeleted(gameId);
        var ct = CancellationToken.None;

        // Act
        await handler.Handle(domainEvent, ct);

        // Assert
        CollectionAssert.AreEqual(new[] { gameId }, notifier.CatalogChangedIds.ToArray());
        Assert.AreEqual(0, notifier.LanPartyChangedIds.Count);
    }

    [TestMethod]
    public async Task Handle_GameModeAdded_SendsCatalogChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyCatalogChangedHandler(notifier);
        var gameId = GameId.New();
        var domainEvent = new GameModeAdded(gameId, GameModeId.Create(Guid.NewGuid()).Value, "Game Mode Name", 5);
        var ct = CancellationToken.None;

        // Act
        await handler.Handle(domainEvent, ct);

        // Assert
        CollectionAssert.AreEqual(new[] { gameId }, notifier.CatalogChangedIds.ToArray());
        Assert.AreEqual(0, notifier.LanPartyChangedIds.Count);
    }

    [TestMethod]
    public async Task Handle_GameModeRenamed_SendsCatalogChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyCatalogChangedHandler(notifier);
        var gameId = GameId.New();
        var domainEvent = new GameModeRenamed(gameId, GameModeId.Create(Guid.NewGuid()).Value, "New Game Mode Name");
        var ct = CancellationToken.None;

        // Act
        await handler.Handle(domainEvent, ct);

        // Assert
        CollectionAssert.AreEqual(new[] { gameId }, notifier.CatalogChangedIds.ToArray());
        Assert.AreEqual(0, notifier.LanPartyChangedIds.Count);
    }

    [TestMethod]
    public async Task Handle_GameModeMaxPlayersChanged_SendsCatalogChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyCatalogChangedHandler(notifier);
        var gameId = GameId.New();
        var domainEvent = new GameModeMaxPlayersChanged(gameId, GameModeId.Create(Guid.NewGuid()).Value, 10);
        var ct = CancellationToken.None;

        // Act
        await handler.Handle(domainEvent, ct);

        // Assert
        CollectionAssert.AreEqual(new[] { gameId }, notifier.CatalogChangedIds.ToArray());
        Assert.AreEqual(0, notifier.LanPartyChangedIds.Count);
    }

    [TestMethod]
    public async Task Handle_GameModeRemoved_SendsCatalogChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyCatalogChangedHandler(notifier);
        var gameId = GameId.New();
        var domainEvent = new GameModeRemoved(gameId, GameModeId.Create(Guid.NewGuid()).Value);
        var ct = CancellationToken.None;

        // Act
        await handler.Handle(domainEvent, ct);

        // Assert
        CollectionAssert.AreEqual(new[] { gameId }, notifier.CatalogChangedIds.ToArray());
        Assert.AreEqual(0, notifier.LanPartyChangedIds.Count);
    }

    [TestMethod]
    public async Task Handle_GameRated_SendsCatalogChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyCatalogChangedHandler(notifier);
        var gameId = GameId.New();
        var domainEvent = new GameRated(gameId, UserId.New(), 5);
        var ct = CancellationToken.None;

        // Act
        await handler.Handle(domainEvent, ct);

        // Assert
        CollectionAssert.AreEqual(new[] { gameId }, notifier.CatalogChangedIds.ToArray());
        Assert.AreEqual(0, notifier.LanPartyChangedIds.Count);
    }

    [TestMethod]
    public async Task Handle_GameRatingChanged_SendsCatalogChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyCatalogChangedHandler(notifier);
        var gameId = GameId.New();
        var domainEvent = new GameRatingChanged(gameId, UserId.New(), 5);
        var ct = CancellationToken.None;

        // Act
        await handler.Handle(domainEvent, ct);

        // Assert
        CollectionAssert.AreEqual(new[] { gameId }, notifier.CatalogChangedIds.ToArray());
        Assert.AreEqual(0, notifier.LanPartyChangedIds.Count);
    }

    [TestMethod]
    public async Task Handle_GameRatingRemoved_SendsCatalogChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyCatalogChangedHandler(notifier);
        var gameId = GameId.New();
        var domainEvent = new GameRatingRemoved(gameId, UserId.New());
        var ct = CancellationToken.None;

        // Act
        await handler.Handle(domainEvent, ct);

        // Assert
        CollectionAssert.AreEqual(new[] { gameId }, notifier.CatalogChangedIds.ToArray());
        Assert.AreEqual(0, notifier.LanPartyChangedIds.Count);
    }

    [TestMethod]
    public async Task Handle_GameOwnershipReported_SendsCatalogChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyCatalogChangedHandler(notifier);
        var gameId = GameId.New();
        var domainEvent = new GameOwnershipReported(gameId, UserId.New());
        var ct = CancellationToken.None;

        // Act
        await handler.Handle(domainEvent, ct);

        // Assert
        CollectionAssert.AreEqual(new[] { gameId }, notifier.CatalogChangedIds.ToArray());
        Assert.AreEqual(0, notifier.LanPartyChangedIds.Count);
    }

    [TestMethod]
    public async Task Handle_GameOwnershipWithdrawn_SendsCatalogChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyCatalogChangedHandler(notifier);
        var gameId = GameId.New();
        var domainEvent = new GameOwnershipWithdrawn(gameId, UserId.New());
        var ct = CancellationToken.None;

        // Act
        await handler.Handle(domainEvent, ct);

        // Assert
        CollectionAssert.AreEqual(new[] { gameId }, notifier.CatalogChangedIds.ToArray());
        Assert.AreEqual(0, notifier.LanPartyChangedIds.Count);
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
