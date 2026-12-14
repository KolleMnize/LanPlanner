using ErrorOr;
using LanPlanner.Application.Features.LanParties;
using LanPlanner.Application.Features.LanParties.GetLanParty;
using LanPlanner.Application.Tests.Fakes;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.FeaturesTests.LanPartiesTests;

[TestClass]
public class GetLanPartyHandlerTests
{
    [TestMethod]
    public async Task Handle_ActorNotAuthenticated_ReturnsActorNotAuthenticated()
    {
        // Arrange
        var actorProvider = new FakeActorProvider()
        {
            ActorToReturn = UserErrors.ActorNotAuthenticated,
        };

        var repository = new InMemoryLanPartyRepository();

        var handler = new GetLanPartyHandler(actorProvider, repository);
        var query = new GetLanPartyQuery(Guid.NewGuid());

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotAuthenticated, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_ActorNotRegistered_ReturnsActorNotRegistered()
    {
        // Arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = UserErrors.ActorNotRegistered,
        };

        var repository = new InMemoryLanPartyRepository();

        var handler = new GetLanPartyHandler(actorProvider, repository);
        var query = new GetLanPartyQuery(Guid.NewGuid());

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotRegistered, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_EmptyLanPartyId_ReturnsLanPartyIdCannotBeEmpty()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var repository = new InMemoryLanPartyRepository();
        var handler = new GetLanPartyHandler(actorProvider, repository);
        var query = new GetLanPartyQuery(Guid.Empty);

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(LanPartyErrors.LanPartyIdCannotBeEmpty, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_LanPartyNotFound_ReturnsNotFound()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();

        var repository = new InMemoryLanPartyRepository();
        var handler = new GetLanPartyHandler(actorProvider, repository);
        var query = new GetLanPartyQuery(Guid.NewGuid());

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(LanPartyErrors.NotFound, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_GetByIdFails_ReturnsError()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var repository = new InMemoryLanPartyRepository
        {
            GetByIdError = Error.Unexpected()
        };
        var handler = new GetLanPartyHandler(actorProvider, repository);
        var query = new GetLanPartyQuery(Guid.NewGuid());

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(Error.Unexpected(), result.FirstError);
    }

    [TestMethod]
    public async Task Handle_ActorNotParticipant_ReturnsNotAParticipant()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();

        var creatorId = UserId.Create(Guid.NewGuid()).Value;
        var userId = UserId.Create(Guid.NewGuid()).Value;
        var lanParty = TestData.LanPartyTestData.CreateLanParty(creatorId);

        var repository = new InMemoryLanPartyRepository([lanParty]);

        var handler = new GetLanPartyHandler(actorProvider, repository);
        var query = new GetLanPartyQuery(lanParty.Id.Value);

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(LanPartyErrors.NotAParticipant, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_ActorIsParticipant_ReturnsDetails()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;

        var creatorId = UserId.Create(Guid.NewGuid()).Value;
        var lanParty = TestData.LanPartyTestData.CreateLanParty(creatorId);
        Success joinResult = lanParty.Join(actorId).Value;

        Guid expectedLanId = lanParty.Id.Value;
        string expectedName = lanParty.Name.Value;
        DateOnly expectedStart = lanParty.Start;
        DateOnly expectedEnd = lanParty.End;
        bool expectedVotingIsOpen = lanParty.VotingIsOpen;
        bool expectedIsEnded = lanParty.IsEnded;

        var repository = new InMemoryLanPartyRepository([lanParty]);

        var handler = new GetLanPartyHandler(actorProvider, repository);
        var query = new GetLanPartyQuery(lanParty.Id.Value);

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.IsFalse(result.IsError);
        Assert.AreEqual(expectedLanId, result.Value.LanParty.Id);
        Assert.AreEqual(expectedName, result.Value.LanParty.Name);
        Assert.AreEqual(expectedStart, result.Value.LanParty.Start);
        Assert.AreEqual(expectedEnd, result.Value.LanParty.End);
        Assert.AreEqual(expectedVotingIsOpen, result.Value.LanParty.VotingIsOpen);
        Assert.AreEqual(expectedIsEnded, result.Value.LanParty.IsEnded);
        Assert.IsFalse(result.IsError);
    }

    [TestMethod]
    public async Task Handle_ActorIsParticipant_ReturnsParticipantsWithModeratorFlag()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;

        var creatorId = UserId.Create(Guid.NewGuid()).Value;
        var lanParty = TestData.LanPartyTestData.CreateLanParty(creatorId);
        Success joinResult = lanParty.Join(actorId).Value;
        var repository = new InMemoryLanPartyRepository([lanParty]);

        var handler = new GetLanPartyHandler(actorProvider, repository);
        var query = new GetLanPartyQuery(lanParty.Id.Value);

        // Act
        var result = await handler.Handle(query);

        // Assert
        var loadedParticipants = result.Value.LanParty.Participants;
        Assert.IsFalse(result.IsError);
        ParticipantDto[] expected =
        [
            new(creatorId.Value, IsModerator: true),
            new(actorId.Value, IsModerator: false),
        ];
        CollectionAssert.AreEquivalent(expected, result.Value.LanParty.Participants.ToList());
    }

    [TestMethod]
    public async Task Handle_LanPartyWithProposals_ReturnsProposedGameModeIds()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;

        var creatorId = UserId.Create(Guid.NewGuid()).Value;
        var lanParty = TestData.LanPartyTestData.CreateLanParty(creatorId);
        Success joinResult = lanParty.Join(actorId).Value;
        var gameModeId1 = GameModeId.Create(Guid.NewGuid()).Value;
        Success proposeResult1 = lanParty.Propose(creatorId, gameModeId1).Value;
        var gameModeId2 = GameModeId.Create(Guid.NewGuid()).Value;
        Success proposeResult2 = lanParty.Propose(creatorId, gameModeId2).Value;
        var repository = new InMemoryLanPartyRepository([lanParty]);

        var handler = new GetLanPartyHandler(actorProvider, repository);
        var query = new GetLanPartyQuery(lanParty.Id.Value);

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.IsFalse(result.IsError);
        var proposedGameModeIds = result.Value.LanParty.ProposedGameModeIds;
        Guid[] expectedGameModeIds =
        [
            gameModeId1.Value,
            gameModeId2.Value,
        ];
        CollectionAssert.AreEquivalent(expectedGameModeIds.ToList(), proposedGameModeIds.ToList());
    }
}
