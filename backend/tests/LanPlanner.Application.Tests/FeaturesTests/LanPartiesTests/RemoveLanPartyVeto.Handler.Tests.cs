using ErrorOr;
using LanPlanner.Application.Features.LanParties.RemoveLanPartyVeto;
using LanPlanner.Application.Tests.Fakes;
using LanPlanner.Application.Tests.TestData;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.FeaturesTests.LanPartiesTests;

[TestClass]
public class RemoveLanPartyVetoHandlerTests
{
    [TestMethod]
    public async Task Handle_ActorNotAuthenticated_ReturnsActorNotAuthenticated()
    {
        // Arrange
        var actorProvider = new FakeActorProvider { ActorToReturn = UserErrors.ActorNotAuthenticated };
        var creator = UserId.New();
        var game = GameTestData.CreateGame();
        var gameModeId = game.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanPartyWithVeto(creator, gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RemoveLanPartyVetoHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new RemoveLanPartyVetoCommand(lanParty.Id.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(UserErrors.ActorNotAuthenticated, result.FirstError);
        Assert.AreEqual(gameModeId, lanParty.GetVeto(creator));
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ActorNotRegistered_ReturnsActorNotRegistered()
    {
        // Arrange
        var actorProvider = new FakeActorProvider { ActorToReturn = UserErrors.ActorNotRegistered };
        var creator = UserId.New();
        var game = GameTestData.CreateGame();
        var gameModeId = game.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanPartyWithVeto(creator, gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RemoveLanPartyVetoHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new RemoveLanPartyVetoCommand(lanParty.Id.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(UserErrors.ActorNotRegistered, result.FirstError);
        Assert.AreEqual(gameModeId, lanParty.GetVeto(creator));
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_EmptyLanPartyId_ReturnsValidationError()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var game = GameTestData.CreateGame();
        var gameModeId = game.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanPartyWithVeto(actorId, gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RemoveLanPartyVetoHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new RemoveLanPartyVetoCommand(Guid.Empty);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.LanPartyIdCannotBeEmpty, result.FirstError);
        Assert.AreEqual(gameModeId, lanParty.GetVeto(actorId));
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_LanPartyNotFound_ReturnsNotFound()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var game = GameTestData.CreateGame();
        var gameModeId = game.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanPartyWithVeto(actorId, gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RemoveLanPartyVetoHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new RemoveLanPartyVetoCommand(Guid.NewGuid());

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.NotFound, result.FirstError);
        Assert.AreEqual(gameModeId, lanParty.GetVeto(actorId));
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_GetByIdFails_ReturnsError()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var game = GameTestData.CreateGame();
        var gameModeId = game.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanPartyWithVeto(actorId, gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty) { GetByIdError = Error.Unexpected() };
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RemoveLanPartyVetoHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new RemoveLanPartyVetoCommand(lanParty.Id.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(Error.Unexpected(), result.FirstError);
        Assert.AreEqual(gameModeId, lanParty.GetVeto(actorId));
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_VotingNotOpen_ReturnsVotingNotOpen()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var game = GameTestData.CreateGame();
        var gameModeId = game.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanPartyWithVetoAndClosedVoting(actorId, gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RemoveLanPartyVetoHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new RemoveLanPartyVetoCommand(lanParty.Id.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.VotingNotOpen, result.FirstError);
        Assert.AreEqual(gameModeId, lanParty.GetVeto(actorId));
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_NotVetoed_ReturnsNotVetoed()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var game = GameTestData.CreateGame();
        var gameModeId = game.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanPartyWithProposal(actorId, gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RemoveLanPartyVetoHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new RemoveLanPartyVetoCommand(lanParty.Id.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.NotVetoed, result.FirstError);
        Assert.IsNull(lanParty.GetVeto(actorId));
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_SaveChangesFails_ReturnsError()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var game = GameTestData.CreateGame();
        var gameModeId = game.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanPartyWithVeto(actorId, gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var unitOfWork = new FakeUnitOfWork { ErrorToReturn = Error.Unexpected() };
        var handler = new RemoveLanPartyVetoHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new RemoveLanPartyVetoCommand(lanParty.Id.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(Error.Unexpected(), result.FirstError);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_GameModeNoLongerExists_RemovesVeto()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        // The game of this mode is in no repository: it was deleted after the veto.
        var deletedGame = GameTestData.CreateGame();
        var gameModeId = deletedGame.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanPartyWithVeto(actorId, gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RemoveLanPartyVetoHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new RemoveLanPartyVetoCommand(lanParty.Id.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.IsError);
        Assert.IsNull(lanParty.GetVeto(actorId));
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ValidCommand_RemovesVetoAndSaves()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var game = GameTestData.CreateGame();
        var gameModeId = game.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanPartyWithVeto(actorId, gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new RemoveLanPartyVetoHandler(actorProvider, lanPartyRepo, unitOfWork);
        var command = new RemoveLanPartyVetoCommand(lanParty.Id.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.IsError);
        Assert.IsNull(lanParty.GetVeto(actorId));
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }
}
