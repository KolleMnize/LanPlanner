using LanPlanner.Application.Features.LanParties;
using LanPlanner.Application.Tests.Fakes;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.LanParties.Events;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.FeaturesTests.LanPartiesTests;

[TestClass]
public class NotifyLanPartyChangedHandlerTests
{
    [TestMethod]
    public async Task Handle_LanPartyCreated_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var lanPartyId = LanPartyId.New();
        var domainEvent = new LanPartyCreated(lanPartyId, "Test Lan Party", DateOnly.MinValue, DateOnly.MinValue);
        var ct = CancellationToken.None;

        // Act
        await handler.Handle(domainEvent, ct);

        // Assert
        CollectionAssert.AreEqual(new[] { lanPartyId }, notifier.LanPartyChangedIds.ToArray());
        Assert.AreEqual(0, notifier.CatalogChangedIds.Count);
    }

    [TestMethod]
    public async Task Handle_LanPartyDetailsChanged_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var lanPartyId = LanPartyId.New();
        var domainEvent = new LanPartyDetailsChanged(lanPartyId, "Updated Lan Party", DateOnly.MinValue, DateOnly.MinValue);
        var ct = CancellationToken.None;

        // Act
        await handler.Handle(domainEvent, ct);

        // Assert
        CollectionAssert.AreEqual(new[] { lanPartyId }, notifier.LanPartyChangedIds.ToArray());
        Assert.AreEqual(0, notifier.CatalogChangedIds.Count);
    }

    [TestMethod]
    public async Task Handle_ParticipantJoined_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var lanPartyId = LanPartyId.New();
        var domainEvent = new ParticipantJoined(lanPartyId, UserId.New());
        var ct = CancellationToken.None;

        // Act
        await handler.Handle(domainEvent, ct);

        // Assert
        CollectionAssert.AreEqual(new[] { lanPartyId }, notifier.LanPartyChangedIds.ToArray());
        Assert.AreEqual(0, notifier.CatalogChangedIds.Count);
    }

    [TestMethod]
    public async Task Handle_ParticipantLeft_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var lanPartyId = LanPartyId.New();
        var domainEvent = new ParticipantLeft(lanPartyId, UserId.New());
        var ct = CancellationToken.None;

        // Act
        await handler.Handle(domainEvent, ct);

        // Assert
        CollectionAssert.AreEqual(new[] { lanPartyId }, notifier.LanPartyChangedIds.ToArray());
        Assert.AreEqual(0, notifier.CatalogChangedIds.Count);
    }

    [TestMethod]
    public async Task Handle_ModeratorAppointed_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var lanPartyId = LanPartyId.New();
        var domainEvent = new ModeratorAppointed(lanPartyId, UserId.New());
        var ct = CancellationToken.None;

        // Act
        await handler.Handle(domainEvent, ct);

        // Assert
        CollectionAssert.AreEqual(new[] { lanPartyId }, notifier.LanPartyChangedIds.ToArray());
        Assert.AreEqual(0, notifier.CatalogChangedIds.Count);
    }

    [TestMethod]
    public async Task Handle_ModeratorDismissed_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var lanPartyId = LanPartyId.New();
        var domainEvent = new ModeratorDismissed(lanPartyId, UserId.New());
        var ct = CancellationToken.None;

        // Act
        await handler.Handle(domainEvent, ct);

        // Assert
        CollectionAssert.AreEqual(new[] { lanPartyId }, notifier.LanPartyChangedIds.ToArray());
        Assert.AreEqual(0, notifier.CatalogChangedIds.Count);
    }

    [TestMethod]
    public async Task Handle_VotingOpened_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var lanPartyId = LanPartyId.New();
        var domainEvent = new VotingOpened(lanPartyId);
        var ct = CancellationToken.None;

        // Act
        await handler.Handle(domainEvent, ct);

        // Assert
        CollectionAssert.AreEqual(new[] { lanPartyId }, notifier.LanPartyChangedIds.ToArray());
        Assert.AreEqual(0, notifier.CatalogChangedIds.Count);
    }

    [TestMethod]
    public async Task Handle_VotingClosed_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var lanPartyId = LanPartyId.New();
        var domainEvent = new VotingClosed(lanPartyId);
        var ct = CancellationToken.None;

        // Act
        await handler.Handle(domainEvent, ct);

        // Assert
        CollectionAssert.AreEqual(new[] { lanPartyId }, notifier.LanPartyChangedIds.ToArray());
        Assert.AreEqual(0, notifier.CatalogChangedIds.Count);
    }

    [TestMethod]
    public async Task Handle_LanPartyEnded_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var lanPartyId = LanPartyId.New();
        var domainEvent = new LanPartyEnded(lanPartyId);
        var ct = CancellationToken.None;

        // Act
        await handler.Handle(domainEvent, ct);

        // Assert
        CollectionAssert.AreEqual(new[] { lanPartyId }, notifier.LanPartyChangedIds.ToArray());
        Assert.AreEqual(0, notifier.CatalogChangedIds.Count);
    }

    [TestMethod]
    public async Task Handle_GameModeProposed_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var lanPartyId = LanPartyId.New();
        var domainEvent = new GameModeProposed(lanPartyId, UserId.New(), GameModeId.Create(Guid.NewGuid()).Value);
        var ct = CancellationToken.None;

        // Act
        await handler.Handle(domainEvent, ct);

        // Assert
        CollectionAssert.AreEqual(new[] { lanPartyId }, notifier.LanPartyChangedIds.ToArray());
        Assert.AreEqual(0, notifier.CatalogChangedIds.Count);
    }

    [TestMethod]
    public async Task Handle_ProposalRemoved_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var lanPartyId = LanPartyId.New();
        var domainEvent = new ProposalRemoved(lanPartyId, UserId.New(), GameModeId.Create(Guid.NewGuid()).Value);
        var ct = CancellationToken.None;

        // Act
        await handler.Handle(domainEvent, ct);

        // Assert
        CollectionAssert.AreEqual(new[] { lanPartyId }, notifier.LanPartyChangedIds.ToArray());
        Assert.AreEqual(0, notifier.CatalogChangedIds.Count);
    }

    [TestMethod]
    public async Task Handle_GameModeUpvoted_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var lanPartyId = LanPartyId.New();
        var domainEvent = new GameModeUpvoted(lanPartyId, UserId.New(), GameModeId.Create(Guid.NewGuid()).Value);
        var ct = CancellationToken.None;

        // Act
        await handler.Handle(domainEvent, ct);

        // Assert
        CollectionAssert.AreEqual(new[] { lanPartyId }, notifier.LanPartyChangedIds.ToArray());
        Assert.AreEqual(0, notifier.CatalogChangedIds.Count);
    }

    [TestMethod]
    public async Task Handle_GameModeDownvoted_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var lanPartyId = LanPartyId.New();
        var domainEvent = new GameModeDownvoted(lanPartyId, UserId.New(), GameModeId.Create(Guid.NewGuid()).Value);
        var ct = CancellationToken.None;

        // Act
        await handler.Handle(domainEvent, ct);

        // Assert
        CollectionAssert.AreEqual(new[] { lanPartyId }, notifier.LanPartyChangedIds.ToArray());
        Assert.AreEqual(0, notifier.CatalogChangedIds.Count);
    }

    [TestMethod]
    public async Task Handle_VoteChanged_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var lanPartyId = LanPartyId.New();
        var domainEvent = new VoteChanged(lanPartyId, UserId.New(), GameModeId.Create(Guid.NewGuid()).Value, VoteDirection.Down);
        var ct = CancellationToken.None;

        // Act
        await handler.Handle(domainEvent, ct);

        // Assert
        CollectionAssert.AreEqual(new[] { lanPartyId }, notifier.LanPartyChangedIds.ToArray());
        Assert.AreEqual(0, notifier.CatalogChangedIds.Count);
    }

    [TestMethod]
    public async Task Handle_VoteRemoved_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var lanPartyId = LanPartyId.New();
        var domainEvent = new VoteRemoved(lanPartyId, UserId.New(), GameModeId.Create(Guid.NewGuid()).Value, VoteDirection.Down);
        var ct = CancellationToken.None;

        // Act
        await handler.Handle(domainEvent, ct);

        // Assert
        CollectionAssert.AreEqual(new[] { lanPartyId }, notifier.LanPartyChangedIds.ToArray());
        Assert.AreEqual(0, notifier.CatalogChangedIds.Count);
    }

    [TestMethod]
    public async Task Handle_GameModeVetoed_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var lanPartyId = LanPartyId.New();
        var domainEvent = new GameModeVetoed(lanPartyId, UserId.New(), GameModeId.Create(Guid.NewGuid()).Value);
        var ct = CancellationToken.None;

        // Act
        await handler.Handle(domainEvent, ct);

        // Assert
        CollectionAssert.AreEqual(new[] { lanPartyId }, notifier.LanPartyChangedIds.ToArray());
        Assert.AreEqual(0, notifier.CatalogChangedIds.Count);
    }

    [TestMethod]
    public async Task Handle_VetoRemoved_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var lanPartyId = LanPartyId.New();
        var domainEvent = new VetoRemoved(lanPartyId, UserId.New(), GameModeId.Create(Guid.NewGuid()).Value);
        var ct = CancellationToken.None;

        // Act
        await handler.Handle(domainEvent, ct);

        // Assert
        CollectionAssert.AreEqual(new[] { lanPartyId }, notifier.LanPartyChangedIds.ToArray());
        Assert.AreEqual(0, notifier.CatalogChangedIds.Count);
    }

    [TestMethod]
    public async Task Handle_NotifierThrows_PropagatesException()
    {
        // Arrange
        var notifier = new FakeLiveNotifier { ExceptionToThrow = new InvalidOperationException() };
        var handler = new NotifyLanPartyChangedHandler(notifier);
        var domainEvent = new LanPartyCreated(LanPartyId.New(), "Test Lan Party", DateOnly.MinValue, DateOnly.MinValue);

        // Act & Assert
        await Assert.ThrowsExactlyAsync<InvalidOperationException>(
            () => handler.Handle(domainEvent, CancellationToken.None));
    }
}
