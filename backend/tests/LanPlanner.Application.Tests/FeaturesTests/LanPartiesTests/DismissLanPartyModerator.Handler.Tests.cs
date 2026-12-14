using ErrorOr;
using LanPlanner.Application.Features.LanParties.DismissLanPartyModerator;
using LanPlanner.Application.Tests.Fakes;
using LanPlanner.Application.Tests.TestData;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.FeaturesTests.LanPartiesTests;

[TestClass]
public class DismissLanPartyModeratorHandlerTests
{
    [TestMethod]
    public async Task Handle_ActorNotAuthenticated_ReturnsActorNotAuthenticated()
    {
        // Arrange
        var actorProvider = new FakeActorProvider { ActorToReturn = UserErrors.ActorNotAuthenticated };
        var target = UserId.New();
        var lanParty = LanPartyTestData.CreateLanParty(UserId.New());
        var participants = lanParty.Participants.ToList();
        var moderators = lanParty.Moderators.ToList();
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new DismissLanPartyModeratorHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new DismissLanPartyModeratorCommand(lanParty.Id.Value, target.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(UserErrors.ActorNotAuthenticated, result.FirstError);
        CollectionAssert.AreEqual(participants, lanParty.Participants.ToList());
        CollectionAssert.AreEqual(moderators, lanParty.Moderators.ToList());
        Assert.HasCount(1, lanPartyRepo.LanParties);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ActorNotRegistered_ReturnsActorNotRegistered()
    {
        // Arrange
        var actorProvider = new FakeActorProvider { ActorToReturn = UserErrors.ActorNotRegistered };
        var target = UserId.New();
        var lanParty = LanPartyTestData.CreateLanParty(UserId.New());
        var participants = lanParty.Participants.ToList();
        var moderators = lanParty.Moderators.ToList();
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new DismissLanPartyModeratorHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new DismissLanPartyModeratorCommand(lanParty.Id.Value, target.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(UserErrors.ActorNotRegistered, result.FirstError);
        CollectionAssert.AreEqual(participants, lanParty.Participants.ToList());
        CollectionAssert.AreEqual(moderators, lanParty.Moderators.ToList());
        Assert.HasCount(1, lanPartyRepo.LanParties);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_EmptyLanPartyId_ReturnsLanPartyIdCannotBeEmpty()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var target = UserId.New();
        var lanParty = LanPartyTestData.CreateLanPartyWithModerator(actorId, target);
        var participants = lanParty.Participants.ToList();
        var moderators = lanParty.Moderators.ToList();
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new DismissLanPartyModeratorHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new DismissLanPartyModeratorCommand(Guid.Empty, target.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.LanPartyIdCannotBeEmpty, result.FirstError);
        CollectionAssert.AreEqual(participants, lanParty.Participants.ToList());
        CollectionAssert.AreEqual(moderators, lanParty.Moderators.ToList());
        Assert.HasCount(1, lanPartyRepo.LanParties);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_EmptyUserId_ReturnsUserIdCannotBeEmpty()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var target = UserId.New();
        var lanParty = LanPartyTestData.CreateLanPartyWithModerator(actorId, target);
        var participants = lanParty.Participants.ToList();
        var moderators = lanParty.Moderators.ToList();
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new DismissLanPartyModeratorHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new DismissLanPartyModeratorCommand(lanParty.Id.Value, Guid.Empty);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(UserErrors.UserIdCannotBeEmpty, result.FirstError);
        CollectionAssert.AreEqual(participants, lanParty.Participants.ToList());
        CollectionAssert.AreEqual(moderators, lanParty.Moderators.ToList());
        Assert.HasCount(1, lanPartyRepo.LanParties);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_LanPartyNotFound_ReturnsNotFound()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var target = UserId.New();
        var lanPartyRepo = new InMemoryLanPartyRepository([]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new DismissLanPartyModeratorHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new DismissLanPartyModeratorCommand(Guid.NewGuid(), target.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.NotFound, result.FirstError);
        Assert.HasCount(0, lanPartyRepo.LanParties);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_GetByIdFails_ReturnsError()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var target = UserId.New();
        var lanPartyRepo = new InMemoryLanPartyRepository([]) { GetByIdError = Error.Unexpected() };
        var unitOfWork = new FakeUnitOfWork();
        var handler = new DismissLanPartyModeratorHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new DismissLanPartyModeratorCommand(Guid.NewGuid(), target.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(Error.Unexpected(), result.FirstError);
        Assert.HasCount(0, lanPartyRepo.LanParties);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_LanPartyEnded_ReturnsEnded()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var target = UserId.New();
        var lanParty = LanPartyTestData.CreateEndedLanParty(actorId);
        var participants = lanParty.Participants.ToList();
        var moderators = lanParty.Moderators.ToList();
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new DismissLanPartyModeratorHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new DismissLanPartyModeratorCommand(lanParty.Id.Value, target.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.Ended, result.FirstError);
        CollectionAssert.AreEqual(participants, lanParty.Participants.ToList());
        CollectionAssert.AreEqual(moderators, lanParty.Moderators.ToList());
        Assert.HasCount(1, lanPartyRepo.LanParties);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ActorNotModerator_ReturnsNotAModerator()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var target = UserId.New();
        var lanParty = LanPartyTestData.CreateLanPartyWithParticipant(UserId.New(), actorId);
        var participants = lanParty.Participants.ToList();
        var moderators = lanParty.Moderators.ToList();
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new DismissLanPartyModeratorHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new DismissLanPartyModeratorCommand(lanParty.Id.Value, target.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.NotAModerator, result.FirstError);
        CollectionAssert.AreEqual(participants, lanParty.Participants.ToList());
        CollectionAssert.AreEqual(moderators, lanParty.Moderators.ToList());
        Assert.HasCount(1, lanPartyRepo.LanParties);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_TargetNotParticipant_ReturnsTargetNotParticipant()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var target = UserId.New();
        var lanParty = LanPartyTestData.CreateLanParty(actorId);
        var participants = lanParty.Participants.ToList();
        var moderators = lanParty.Moderators.ToList();
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new DismissLanPartyModeratorHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new DismissLanPartyModeratorCommand(lanParty.Id.Value, target.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.TargetNotParticipant, result.FirstError);
        CollectionAssert.AreEqual(participants, lanParty.Participants.ToList());
        CollectionAssert.AreEqual(moderators, lanParty.Moderators.ToList());
        Assert.HasCount(1, lanPartyRepo.LanParties);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_TargetNotModerator_ReturnsTargetNotModerator()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var target = UserId.New();
        var lanParty = LanPartyTestData.CreateLanPartyWithParticipant(actorId, target);
        var participants = lanParty.Participants.ToList();
        var moderators = lanParty.Moderators.ToList();
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new DismissLanPartyModeratorHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new DismissLanPartyModeratorCommand(lanParty.Id.Value, target.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.TargetNotModerator, result.FirstError);
        CollectionAssert.AreEqual(participants, lanParty.Participants.ToList());
        CollectionAssert.AreEqual(moderators, lanParty.Moderators.ToList());
        Assert.HasCount(1, lanPartyRepo.LanParties);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_TargetIsLastModerator_ReturnsLastModerator()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var target = UserId.New();
        target = actorId;
        var lanParty = LanPartyTestData.CreateLanPartyWithParticipant(actorId, UserId.New());
        var participants = lanParty.Participants.ToList();
        var moderators = lanParty.Moderators.ToList();
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new DismissLanPartyModeratorHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new DismissLanPartyModeratorCommand(lanParty.Id.Value, target.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.LastModerator, result.FirstError);
        CollectionAssert.AreEqual(participants, lanParty.Participants.ToList());
        CollectionAssert.AreEqual(moderators, lanParty.Moderators.ToList());
        Assert.HasCount(1, lanPartyRepo.LanParties);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_SaveChangesFails_ReturnsError()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var target = UserId.New();
        var lanParty = LanPartyTestData.CreateLanPartyWithModerator(actorId, target);
        var participants = lanParty.Participants.ToList();
        var moderators = lanParty.Moderators.ToList();
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]);
        var unitOfWork = new FakeUnitOfWork { ErrorToReturn = Error.Unexpected() };
        var handler = new DismissLanPartyModeratorHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new DismissLanPartyModeratorCommand(lanParty.Id.Value, target.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(Error.Unexpected(), result.FirstError);
        Assert.HasCount(1, lanPartyRepo.LanParties);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ValidCommand_RemovesModeratorRoleFromTarget()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var target = UserId.New();
        var lanParty = LanPartyTestData.CreateLanPartyWithModerator(actorId, target);
        var participants = lanParty.Participants.ToList();
        var moderators = lanParty.Moderators.ToList();
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new DismissLanPartyModeratorHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new DismissLanPartyModeratorCommand(lanParty.Id.Value, target.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.IsError);
        CollectionAssert.DoesNotContain(lanParty.Moderators.ToList(), target);
        CollectionAssert.Contains(lanParty.Participants.ToList(), target);
        Assert.HasCount(1, lanPartyRepo.LanParties);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ValidCommand_CallsSaveChangesOnce()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var target = UserId.New();
        var lanParty = LanPartyTestData.CreateLanPartyWithModerator(actorId, target);
        var participants = lanParty.Participants.ToList();
        var moderators = lanParty.Moderators.ToList();
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new DismissLanPartyModeratorHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new DismissLanPartyModeratorCommand(lanParty.Id.Value, target.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.IsError);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
        Assert.HasCount(1, lanPartyRepo.LanParties);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }
}
