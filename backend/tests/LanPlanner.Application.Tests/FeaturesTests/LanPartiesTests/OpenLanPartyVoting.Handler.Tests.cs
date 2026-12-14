using ErrorOr;
using LanPlanner.Application.Features.LanParties.OpenLanPartyVoting;
using LanPlanner.Application.Tests.Fakes;
using LanPlanner.Application.Tests.TestData;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.FeaturesTests.LanPartiesTests;

[TestClass]
public class OpenLanPartyVotingHandlerTests
{
    [TestMethod]
    public async Task Handle_ActorNotAuthenticated_ReturnsActorNotAuthenticated()
    {
        // Arrange
        var actorProvider = new FakeActorProvider { ActorToReturn = UserErrors.ActorNotAuthenticated };
        var actorId = actorProvider.ActorToReturn.IsError ? UserId.New() : actorProvider.ActorToReturn.Value.UserId;
        var lanParty = LanPartyTestData.CreateLanPartyWithClosedVoting(actorId);
        var votingIsOpen = lanParty.VotingIsOpen;
        var isEnded = lanParty.IsEnded;
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new OpenLanPartyVotingHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new OpenLanPartyVotingCommand(lanParty.Id.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(UserErrors.ActorNotAuthenticated, result.FirstError);
        Assert.AreEqual(votingIsOpen, lanParty.VotingIsOpen);
        Assert.AreEqual(isEnded, lanParty.IsEnded);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ActorNotRegistered_ReturnsActorNotRegistered()
    {
        // Arrange
        var actorProvider = new FakeActorProvider { ActorToReturn = UserErrors.ActorNotRegistered };
        var actorId = actorProvider.ActorToReturn.IsError ? UserId.New() : actorProvider.ActorToReturn.Value.UserId;
        var lanParty = LanPartyTestData.CreateLanPartyWithClosedVoting(actorId);
        var votingIsOpen = lanParty.VotingIsOpen;
        var isEnded = lanParty.IsEnded;
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new OpenLanPartyVotingHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new OpenLanPartyVotingCommand(lanParty.Id.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(UserErrors.ActorNotRegistered, result.FirstError);
        Assert.AreEqual(votingIsOpen, lanParty.VotingIsOpen);
        Assert.AreEqual(isEnded, lanParty.IsEnded);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_EmptyLanPartyId_ReturnsLanPartyIdCannotBeEmpty()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.IsError ? UserId.New() : actorProvider.ActorToReturn.Value.UserId;
        var lanParty = LanPartyTestData.CreateLanPartyWithClosedVoting(actorId);
        var votingIsOpen = lanParty.VotingIsOpen;
        var isEnded = lanParty.IsEnded;
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new OpenLanPartyVotingHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new OpenLanPartyVotingCommand(Guid.Empty);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.LanPartyIdCannotBeEmpty, result.FirstError);
        Assert.AreEqual(votingIsOpen, lanParty.VotingIsOpen);
        Assert.AreEqual(isEnded, lanParty.IsEnded);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_LanPartyNotFound_ReturnsNotFound()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.IsError ? UserId.New() : actorProvider.ActorToReturn.Value.UserId;
        var lanParty = LanPartyTestData.CreateLanPartyWithClosedVoting(actorId);
        var votingIsOpen = lanParty.VotingIsOpen;
        var isEnded = lanParty.IsEnded;
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new OpenLanPartyVotingHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new OpenLanPartyVotingCommand(Guid.NewGuid());

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.NotFound, result.FirstError);
        Assert.AreEqual(votingIsOpen, lanParty.VotingIsOpen);
        Assert.AreEqual(isEnded, lanParty.IsEnded);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_GetByIdFails_ReturnsError()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.IsError ? UserId.New() : actorProvider.ActorToReturn.Value.UserId;
        var lanParty = LanPartyTestData.CreateLanPartyWithClosedVoting(actorId);
        var votingIsOpen = lanParty.VotingIsOpen;
        var isEnded = lanParty.IsEnded;
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]) { GetByIdError = Error.Unexpected() };
        var unitOfWork = new FakeUnitOfWork();
        var handler = new OpenLanPartyVotingHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new OpenLanPartyVotingCommand(lanParty.Id.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(Error.Unexpected(), result.FirstError);
        Assert.AreEqual(votingIsOpen, lanParty.VotingIsOpen);
        Assert.AreEqual(isEnded, lanParty.IsEnded);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ActorNotModerator_ReturnsNotAModerator()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.IsError ? UserId.New() : actorProvider.ActorToReturn.Value.UserId;
        var lanParty = LanPartyTestData.CreateLanPartyWithParticipant(UserId.New(), actorId);
        var votingIsOpen = lanParty.VotingIsOpen;
        var isEnded = lanParty.IsEnded;
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new OpenLanPartyVotingHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new OpenLanPartyVotingCommand(lanParty.Id.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.NotAModerator, result.FirstError);
        Assert.AreEqual(votingIsOpen, lanParty.VotingIsOpen);
        Assert.AreEqual(isEnded, lanParty.IsEnded);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_LanPartyEnded_ReturnsEnded()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.IsError ? UserId.New() : actorProvider.ActorToReturn.Value.UserId;
        var lanParty = LanPartyTestData.CreateEndedLanParty(actorId);
        var votingIsOpen = lanParty.VotingIsOpen;
        var isEnded = lanParty.IsEnded;
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new OpenLanPartyVotingHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new OpenLanPartyVotingCommand(lanParty.Id.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.Ended, result.FirstError);
        Assert.AreEqual(votingIsOpen, lanParty.VotingIsOpen);
        Assert.AreEqual(isEnded, lanParty.IsEnded);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_VotingAlreadyOpen_ReturnsVotingNotClosed()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.IsError ? UserId.New() : actorProvider.ActorToReturn.Value.UserId;
        var lanParty = LanPartyTestData.CreateLanParty(actorId);
        var votingIsOpen = lanParty.VotingIsOpen;
        var isEnded = lanParty.IsEnded;
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new OpenLanPartyVotingHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new OpenLanPartyVotingCommand(lanParty.Id.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.VotingNotClosed, result.FirstError);
        Assert.AreEqual(votingIsOpen, lanParty.VotingIsOpen);
        Assert.AreEqual(isEnded, lanParty.IsEnded);
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_SaveChangesFails_ReturnsError()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var lanParty = LanPartyTestData.CreateLanPartyWithClosedVoting(actorId);
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]);
        var unitOfWork = new FakeUnitOfWork() { ErrorToReturn = Error.Unexpected() };
        var handler = new OpenLanPartyVotingHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new OpenLanPartyVotingCommand(lanParty.Id.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(Error.Unexpected(), result.FirstError);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ValidCommand_OpensVoting()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var lanParty = LanPartyTestData.CreateLanPartyWithClosedVoting(actorId);
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new OpenLanPartyVotingHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new OpenLanPartyVotingCommand(lanParty.Id.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.IsError);
        Assert.IsTrue(lanParty.VotingIsOpen);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ValidCommand_CallsSaveChangesOnce()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var lanParty = LanPartyTestData.CreateLanPartyWithClosedVoting(actorId);
        var lanPartyRepo = new InMemoryLanPartyRepository([lanParty]);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new OpenLanPartyVotingHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new OpenLanPartyVotingCommand(lanParty.Id.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.IsError);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }
}
