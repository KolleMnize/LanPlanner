using ErrorOr;
using LanPlanner.Application.Features.LanParties.CastLanPartyVeto;
using LanPlanner.Application.Tests.Fakes;
using LanPlanner.Application.Tests.TestData;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.FeaturesTests.LanPartiesTests;

[TestClass]
public class CastLanPartyVetoHandlerTests
{
    [TestMethod]
    public async Task Handle_ActorNotAuthenticated_ReturnsActorNotAuthenticated()
    {
        // Arrange
        var actorProvider = new FakeActorProvider { ActorToReturn = UserErrors.ActorNotAuthenticated };
        var creator = UserId.New();
        var game = GameTestData.CreateGame();
        var gameModeId = game.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanPartyWithProposal(creator, gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CastLanPartyVetoHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new CastLanPartyVetoCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(UserErrors.ActorNotAuthenticated, result.FirstError);
        Assert.IsNull(lanParty.GetVeto(creator));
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
        var lanParty = LanPartyTestData.CreateLanPartyWithProposal(creator, gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CastLanPartyVetoHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new CastLanPartyVetoCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(UserErrors.ActorNotRegistered, result.FirstError);
        Assert.IsNull(lanParty.GetVeto(creator));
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
        var lanParty = LanPartyTestData.CreateLanPartyWithProposal(actorId, gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CastLanPartyVetoHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new CastLanPartyVetoCommand(Guid.Empty, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.LanPartyIdCannotBeEmpty, result.FirstError);
        Assert.IsNull(lanParty.GetVeto(actorId));
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_EmptyGameModeId_ReturnsGameModeIdCannotBeEmpty()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var game = GameTestData.CreateGame();
        var gameModeId = game.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanPartyWithProposal(actorId, gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CastLanPartyVetoHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new CastLanPartyVetoCommand(lanParty.Id.Value, Guid.Empty);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(GameErrors.GameModeIdCannotBeEmpty, result.FirstError);
        Assert.IsNull(lanParty.GetVeto(actorId));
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
        var lanParty = LanPartyTestData.CreateLanPartyWithProposal(actorId, gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CastLanPartyVetoHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new CastLanPartyVetoCommand(Guid.NewGuid(), gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.NotFound, result.FirstError);
        Assert.IsNull(lanParty.GetVeto(actorId));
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
        var lanParty = LanPartyTestData.CreateLanPartyWithProposal(actorId, gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty) { GetByIdError = Error.Unexpected() };
        var gameRepo = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CastLanPartyVetoHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new CastLanPartyVetoCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(Error.Unexpected(), result.FirstError);
        Assert.IsNull(lanParty.GetVeto(actorId));
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_GameModeDoesNotExist_ReturnsGameModeNotFound()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        // The game of this mode is in no repository: it was deleted after the proposal.
        var deletedGame = GameTestData.CreateGame();
        var gameModeId = deletedGame.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanPartyWithProposal(actorId, gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(GameTestData.CreateGame());
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CastLanPartyVetoHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new CastLanPartyVetoCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(GameErrors.GameModeNotFound, result.FirstError);
        Assert.IsNull(lanParty.GetVeto(actorId));
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_GameModeExistsFails_ReturnsError()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var game = GameTestData.CreateGame();
        var gameModeId = game.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanPartyWithProposal(actorId, gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(game) { GameModeExistsError = Error.Unexpected() };
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CastLanPartyVetoHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new CastLanPartyVetoCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(Error.Unexpected(), result.FirstError);
        Assert.IsNull(lanParty.GetVeto(actorId));
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ActorNotAParticipant_ReturnsNotAParticipant()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var creator = UserId.New();
        var game = GameTestData.CreateGame();
        var gameModeId = game.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanPartyWithProposal(creator, gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CastLanPartyVetoHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new CastLanPartyVetoCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.NotAParticipant, result.FirstError);
        Assert.IsNull(lanParty.GetVeto(actorId));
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
        var lanParty = LanPartyTestData.CreateLanPartyWithProposalAndClosedVoting(actorId, gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CastLanPartyVetoHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new CastLanPartyVetoCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.VotingNotOpen, result.FirstError);
        Assert.IsNull(lanParty.GetVeto(actorId));
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_GameModeNotProposed_ReturnsGameModeNotProposed()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var game = GameTestData.CreateGame();
        var gameModeId = game.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanParty(actorId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CastLanPartyVetoHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new CastLanPartyVetoCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.GameModeNotProposed, result.FirstError);
        Assert.IsNull(lanParty.GetVeto(actorId));
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_AlreadyVetoed_ReturnsAlreadyVetoed()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var game = GameTestData.CreateGame();
        var gameModeId = game.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanPartyWithVeto(actorId, gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CastLanPartyVetoHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new CastLanPartyVetoCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.AlreadyVetoed, result.FirstError);
        Assert.AreEqual(gameModeId, lanParty.GetVeto(actorId));
        Assert.AreEqual(0, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_AlreadyVetoedOtherMode_ReturnsAlreadyVetoed()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var game = GameTestData.CreateGameWithMode();
        var vetoedModeId = game.GameModes[0].Id;
        var otherModeId = game.GameModes[1].Id;
        var lanParty = LanPartyTestData.CreateLanPartyWithVeto(actorId, vetoedModeId);
        if (lanParty.Propose(actorId, otherModeId).IsError)
            throw new InvalidOperationException("Failed to propose second game mode");
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CastLanPartyVetoHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new CastLanPartyVetoCommand(lanParty.Id.Value, otherModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(LanPartyErrors.AlreadyVetoed, result.FirstError);
        Assert.AreEqual(vetoedModeId, lanParty.GetVeto(actorId));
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
        var lanParty = LanPartyTestData.CreateLanPartyWithProposal(actorId, gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork { ErrorToReturn = Error.Unexpected() };
        var handler = new CastLanPartyVetoHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new CastLanPartyVetoCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.AreEqual(Error.Unexpected(), result.FirstError);
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }

    [TestMethod]
    public async Task Handle_ValidCommand_AddsVetoAndSaves()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var game = GameTestData.CreateGame();
        var gameModeId = game.GameModes[0].Id;
        var lanParty = LanPartyTestData.CreateLanPartyWithProposal(actorId, gameModeId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var gameRepo = new InMemoryGameRepository(game);
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CastLanPartyVetoHandler(actorProvider, lanPartyRepo, gameRepo, unitOfWork);
        var command = new CastLanPartyVetoCommand(lanParty.Id.Value, gameModeId.Value);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.IsError);
        Assert.AreEqual(gameModeId, lanParty.GetVeto(actorId));
        Assert.AreEqual(1, unitOfWork.SaveChangesCalls);
    }
}
