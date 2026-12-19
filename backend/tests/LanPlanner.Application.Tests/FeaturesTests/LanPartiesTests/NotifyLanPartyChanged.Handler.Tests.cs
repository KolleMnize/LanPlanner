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
    public void Handle_LanPartyCreated_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var domainEvent = new LanPartyCreated(LanPartyId.New(), "Test Lan Party", DateOnly.MinValue, DateOnly.MinValue);
        var ct = CancellationToken.None;

        // Act
        handler.Handle(domainEvent, ct).Wait();

        // Assert
        Assert.AreEqual(1, notifier.LanPartyChangedCalls);
    }

    [TestMethod]
    public void Handle_LanPartyDetailsChanged_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var domainEvent = new LanPartyDetailsChanged(LanPartyId.New(), "Updated Lan Party", DateOnly.MinValue, DateOnly.MinValue);
        var ct = CancellationToken.None;

        // Act
        handler.Handle(domainEvent, ct).Wait();

        // Assert
        Assert.AreEqual(1, notifier.LanPartyChangedCalls);
    }

    [TestMethod]
    public void Handle_ParticipantJoined_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var domainEvent = new ParticipantJoined(LanPartyId.New(), UserId.New());
        var ct = CancellationToken.None;

        // Act
        handler.Handle(domainEvent, ct).Wait();

        // Assert
        Assert.AreEqual(1, notifier.LanPartyChangedCalls);
    }

    [TestMethod]
    public void Handle_ParticipantLeft_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var domainEvent = new ParticipantLeft(LanPartyId.New(), UserId.New());
        var ct = CancellationToken.None;

        // Act
        handler.Handle(domainEvent, ct).Wait();

        // Assert
        Assert.AreEqual(1, notifier.LanPartyChangedCalls);
    }

    [TestMethod]
    public void Handle_ModeratorAppointed_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var domainEvent = new ModeratorAppointed(LanPartyId.New(), UserId.New());
        var ct = CancellationToken.None;

        // Act
        handler.Handle(domainEvent, ct).Wait();

        // Assert
        Assert.AreEqual(1, notifier.LanPartyChangedCalls);
    }

    [TestMethod]
    public void Handle_ModeratorDismissed_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var domainEvent = new ModeratorDismissed(LanPartyId.New(), UserId.New());
        var ct = CancellationToken.None;

        // Act
        handler.Handle(domainEvent, ct).Wait();

        // Assert
        Assert.AreEqual(1, notifier.LanPartyChangedCalls);
    }

    [TestMethod]
    public void Handle_VotingOpened_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var domainEvent = new VotingOpened(LanPartyId.New());
        var ct = CancellationToken.None;

        // Act
        handler.Handle(domainEvent, ct).Wait();

        // Assert
        Assert.AreEqual(1, notifier.LanPartyChangedCalls);
    }

    [TestMethod]
    public void Handle_VotingClosed_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var domainEvent = new VotingClosed(LanPartyId.New());
        var ct = CancellationToken.None;

        // Act
        handler.Handle(domainEvent, ct).Wait();

        // Assert
        Assert.AreEqual(1, notifier.LanPartyChangedCalls);
    }

    [TestMethod]
    public void Handle_LanPartyEnded_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var domainEvent = new LanPartyEnded(LanPartyId.New());
        var ct = CancellationToken.None;

        // Act
        handler.Handle(domainEvent, ct).Wait();

        // Assert
        Assert.AreEqual(1, notifier.LanPartyChangedCalls);
    }

    [TestMethod]
    public void Handle_GameModeProposed_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var domainEvent = new GameModeProposed(LanPartyId.New(), UserId.New(), GameModeId.Create(Guid.NewGuid()).Value);
        var ct = CancellationToken.None;

        // Act
        handler.Handle(domainEvent, ct).Wait();

        // Assert
        Assert.AreEqual(1, notifier.LanPartyChangedCalls);
    }

    [TestMethod]
    public void Handle_ProposalRemoved_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var domainEvent = new ProposalRemoved(LanPartyId.New(), UserId.New(), GameModeId.Create(Guid.NewGuid()).Value);
        var ct = CancellationToken.None;

        // Act
        handler.Handle(domainEvent, ct).Wait();

        // Assert
        Assert.AreEqual(1, notifier.LanPartyChangedCalls);
    }

    [TestMethod]
    public void Handle_GameModeUpvoted_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var domainEvent = new GameModeUpvoted(LanPartyId.New(), UserId.New(), GameModeId.Create(Guid.NewGuid()).Value);
        var ct = CancellationToken.None;

        // Act
        handler.Handle(domainEvent, ct).Wait();

        // Assert
        Assert.AreEqual(1, notifier.LanPartyChangedCalls);
    }

    [TestMethod]
    public void Handle_GameModeDownvoted_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var domainEvent = new GameModeDownvoted(LanPartyId.New(), UserId.New(), GameModeId.Create(Guid.NewGuid()).Value);
        var ct = CancellationToken.None;

        // Act
        handler.Handle(domainEvent, ct).Wait();

        // Assert
        Assert.AreEqual(1, notifier.LanPartyChangedCalls);
    }

    [TestMethod]
    public void Handle_VoteChanged_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var domainEvent = new VoteChanged(LanPartyId.New(), UserId.New(), GameModeId.Create(Guid.NewGuid()).Value, VoteDirection.Down);
        var ct = CancellationToken.None;

        // Act
        handler.Handle(domainEvent, ct).Wait();

        // Assert
        Assert.AreEqual(1, notifier.LanPartyChangedCalls);
    }

    [TestMethod]
    public void Handle_VoteRemoved_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var domainEvent = new VoteRemoved(LanPartyId.New(), UserId.New(), GameModeId.Create(Guid.NewGuid()).Value, VoteDirection.Down);
        var ct = CancellationToken.None;

        // Act
        handler.Handle(domainEvent, ct).Wait();

        // Assert
        Assert.AreEqual(1, notifier.LanPartyChangedCalls);
    }

    [TestMethod]
    public void Handle_GameModeVetoed_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var domainEvent = new GameModeVetoed(LanPartyId.New(), UserId.New(), GameModeId.Create(Guid.NewGuid()).Value);
        var ct = CancellationToken.None;

        // Act
        handler.Handle(domainEvent, ct).Wait();

        // Assert
        Assert.AreEqual(1, notifier.LanPartyChangedCalls);
    }

    [TestMethod]
    public void Handle_VetoRemoved_SendsLanPartyChanged()
    {
        // Arrange
        var notifier = new FakeLiveNotifier();
        var handler = new NotifyLanPartyChangedHandler(notifier);

        var domainEvent = new VetoRemoved(LanPartyId.New(), UserId.New(), GameModeId.Create(Guid.NewGuid()).Value);
        var ct = CancellationToken.None;

        // Act
        handler.Handle(domainEvent, ct).Wait();

        // Assert
        Assert.AreEqual(1, notifier.LanPartyChangedCalls);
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
