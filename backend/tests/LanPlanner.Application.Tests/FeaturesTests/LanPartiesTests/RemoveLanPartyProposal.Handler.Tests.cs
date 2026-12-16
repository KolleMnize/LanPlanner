using ErrorOr;
using LanPlanner.Application.Features.LanParties.RemoveLanPartyProposal;
using LanPlanner.Application.Tests.Fakes;
using LanPlanner.Application.Tests.TestData;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.FeaturesTests.LanPartiesTests;

[TestClass]
public class RemoveLanPartyProposalHandlerTests
{
    [TestMethod]
    public async Task Handle_ActorNotRegistered_ReturnsActorNotRegistered()
    {
        // Arrange
        var actorProvider = new FakeActorProvider { ActorToReturn = UserErrors.ActorNotRegistered };
        var gameModeId = GameModeId.Create(Guid.NewGuid()).Value;
        var lanParty = LanPartyTestData.CreateLanPartyWithProposal(UserId.New(), gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RemoveLanPartyProposalHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new RemoveLanPartyProposalCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(UserErrors.ActorNotRegistered, result.FirstError);
        CollectionAssert.AreEqual(new[] { gameModeId }, lanParty.Proposals.ToArray());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_InvalidLanPartyId_ReturnsValidationError()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var gameModeId = GameModeId.Create(Guid.NewGuid()).Value;
        var lanParty = LanPartyTestData.CreateLanPartyWithProposal(actorId, gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RemoveLanPartyProposalHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new RemoveLanPartyProposalCommand(Guid.Empty, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.LanPartyIdCannotBeEmpty, result.FirstError);
        CollectionAssert.AreEqual(new[] { gameModeId }, lanParty.Proposals.ToArray());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_InvalidGameModeId_ReturnsValidationError()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var gameModeId = GameModeId.Create(Guid.NewGuid()).Value;
        var lanParty = LanPartyTestData.CreateLanPartyWithProposal(actorId, gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RemoveLanPartyProposalHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new RemoveLanPartyProposalCommand(lanParty.Id.Value, Guid.Empty);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(GameErrors.GameModeIdCannotBeEmpty, result.FirstError);
        CollectionAssert.AreEqual(new[] { gameModeId }, lanParty.Proposals.ToArray());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_LanPartyNotFound_ReturnsNotFound()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var gameModeId = GameModeId.Create(Guid.NewGuid()).Value;
        var lanParty = LanPartyTestData.CreateLanPartyWithProposal(actorId, gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RemoveLanPartyProposalHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new RemoveLanPartyProposalCommand(Guid.NewGuid(), gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.NotFound, result.FirstError);
        CollectionAssert.AreEqual(new[] { gameModeId }, lanParty.Proposals.ToArray());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_GetByIdFails_ReturnsError()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var gameModeId = GameModeId.Create(Guid.NewGuid()).Value;
        var lanParty = LanPartyTestData.CreateLanPartyWithProposal(actorId, gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty) { GetByIdError = Error.Unexpected() };
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RemoveLanPartyProposalHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new RemoveLanPartyProposalCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(Error.Unexpected(), result.FirstError);
        CollectionAssert.AreEqual(new[] { gameModeId }, lanParty.Proposals.ToArray());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ActorNotModerator_ReturnsNotAModerator()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var gameModeId = GameModeId.Create(Guid.NewGuid()).Value;
        var lanParty = LanPartyTestData.CreateLanPartyWithProposal(UserId.New(), gameModeId);
        lanParty.Join(actorId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RemoveLanPartyProposalHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new RemoveLanPartyProposalCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.NotAModerator, result.FirstError);
        CollectionAssert.AreEqual(new[] { gameModeId }, lanParty.Proposals.ToArray());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_VotingNotOpen_ReturnsVotingNotOpen()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var gameModeId = GameModeId.Create(Guid.NewGuid()).Value;
        var lanParty = LanPartyTestData.CreateLanPartyWithProposal(actorId, gameModeId);
        lanParty.CloseVoting(actorId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RemoveLanPartyProposalHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new RemoveLanPartyProposalCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.VotingNotOpen, result.FirstError);
        CollectionAssert.AreEqual(new[] { gameModeId }, lanParty.Proposals.ToArray());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_GameModeNotProposed_ReturnsGameModeNotProposed()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var gameModeId = GameModeId.Create(Guid.NewGuid()).Value;
        var lanParty = LanPartyTestData.CreateLanPartyWithProposal(actorId, gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RemoveLanPartyProposalHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new RemoveLanPartyProposalCommand(lanParty.Id.Value, Guid.NewGuid());

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.GameModeNotProposed, result.FirstError);
        CollectionAssert.AreEqual(new[] { gameModeId }, lanParty.Proposals.ToArray());
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_SaveChangesFails_ReturnsError()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var gameModeId = GameModeId.Create(Guid.NewGuid()).Value;
        var lanParty = LanPartyTestData.CreateLanPartyWithProposal(actorId, gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var unitOfWork = new FakeUnitOfWork() { ErrorToReturn = Error.Unexpected() };
        var handler = new RemoveLanPartyProposalHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new RemoveLanPartyProposalCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(Error.Unexpected(), result.FirstError);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ValidCommand_RemovesProposal()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var gameModeId = GameModeId.Create(Guid.NewGuid()).Value;
        var lanParty = LanPartyTestData.CreateLanPartyWithProposal(actorId, gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RemoveLanPartyProposalHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new RemoveLanPartyProposalCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.IsError);
        Assert.AreEqual(0, lanParty.Proposals.Count);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_GameModeNoLongerExists_RemovesProposal()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        // The game of this mode is in no repository: it was deleted after the proposal.
        var deletedGame = GameTestData.CreateGame();
        var gameModeId = deletedGame.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanPartyWithProposal(actorId, gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RemoveLanPartyProposalHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new RemoveLanPartyProposalCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.IsError);
        Assert.AreEqual(0, lanParty.Proposals.Count);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }
}
