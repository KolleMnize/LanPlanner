using ErrorOr;
using LanPlanner.Application.Features.LanParties;
using LanPlanner.Application.Features.LanParties.GetLanParty;
using LanPlanner.Application.Tests.Fakes;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.FeaturesTests.LanPartiesTests;

[TestClass]
public class GetLanPartyHandlerTests
{
    private static LanPartyDto CreateLanPartyDto(params ParticipantDto[] participants) => new(
        Guid.NewGuid(),
        "Winter-LAN",
        new DateOnly(2026, 12, 27),
        new DateOnly(2026, 12, 29),
        VotingIsOpen: false,
        IsEnded: false,
        participants,
        [Guid.NewGuid()]);

    [TestMethod]
    public async Task Handle_ActorNotAuthenticated_ReturnsActorNotAuthenticated()
    {
        // Arrange
        var actorProvider = new FakeActorProvider()
        {
            ActorToReturn = UserErrors.ActorNotAuthenticated,
        };
        var lanPartyDetailsQuery = new FakeLanPartyDetailsQuery();
        var handler = new GetLanPartyHandler(actorProvider, lanPartyDetailsQuery);
        var query = new GetLanPartyQuery(Guid.NewGuid());

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotAuthenticated, result.FirstError);
        Assert.AreEqual(0, lanPartyDetailsQuery.GetByIdCalls);
    }

    [TestMethod]
    public async Task Handle_ActorNotRegistered_ReturnsActorNotRegistered()
    {
        // Arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = UserErrors.ActorNotRegistered,
        };
        var lanPartyDetailsQuery = new FakeLanPartyDetailsQuery();
        var handler = new GetLanPartyHandler(actorProvider, lanPartyDetailsQuery);
        var query = new GetLanPartyQuery(Guid.NewGuid());

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotRegistered, result.FirstError);
        Assert.AreEqual(0, lanPartyDetailsQuery.GetByIdCalls);
    }

    [TestMethod]
    public async Task Handle_EmptyLanPartyId_ReturnsLanPartyIdCannotBeEmpty()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var lanPartyDetailsQuery = new FakeLanPartyDetailsQuery();
        var handler = new GetLanPartyHandler(actorProvider, lanPartyDetailsQuery);
        var query = new GetLanPartyQuery(Guid.Empty);

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(LanPartyErrors.LanPartyIdCannotBeEmpty, result.FirstError);
        Assert.AreEqual(0, lanPartyDetailsQuery.GetByIdCalls);
    }

    [TestMethod]
    public async Task Handle_LanPartyNotFound_ReturnsNotFound()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var lanPartyDetailsQuery = new FakeLanPartyDetailsQuery();
        var handler = new GetLanPartyHandler(actorProvider, lanPartyDetailsQuery);
        var query = new GetLanPartyQuery(Guid.NewGuid());

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(LanPartyErrors.NotFound, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_QueryFails_ReturnsError()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var lanPartyDetailsQuery = new FakeLanPartyDetailsQuery
        {
            GetByIdError = Error.Unexpected()
        };
        var handler = new GetLanPartyHandler(actorProvider, lanPartyDetailsQuery);
        var query = new GetLanPartyQuery(Guid.NewGuid());

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(Error.Unexpected(), result.FirstError);
    }

    [TestMethod]
    public async Task Handle_ActorIsParticipant_PassesLanPartyIdToQuery()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var lanParty = CreateLanPartyDto(new ParticipantDto(actorId.Value, "Anna", IsModerator: true));
        var lanPartyDetailsQuery = new FakeLanPartyDetailsQuery(lanParty);
        var handler = new GetLanPartyHandler(actorProvider, lanPartyDetailsQuery);
        var query = new GetLanPartyQuery(lanParty.Id);

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.IsFalse(result.IsError);
        Assert.AreEqual(1, lanPartyDetailsQuery.GetByIdCalls);
        Assert.AreEqual(LanPartyId.Create(lanParty.Id).Value, lanPartyDetailsQuery.ReceivedLanPartyId);
    }

    [TestMethod]
    public async Task Handle_ActorNotParticipant_ReturnsNotAParticipant()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var lanParty = CreateLanPartyDto(new ParticipantDto(Guid.NewGuid(), "Ben", IsModerator: true));
        var lanPartyDetailsQuery = new FakeLanPartyDetailsQuery(lanParty);
        var handler = new GetLanPartyHandler(actorProvider, lanPartyDetailsQuery);
        var query = new GetLanPartyQuery(lanParty.Id);

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(LanPartyErrors.NotAParticipant, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_ActorIsParticipant_ReturnsDtoWithParticipantNames()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        ParticipantDto[] participants =
        [
            new(Guid.NewGuid(), "Ben", IsModerator: true),
            new(actorId.Value, "Anna", IsModerator: false),
        ];
        var lanParty = CreateLanPartyDto(participants);
        var lanPartyDetailsQuery = new FakeLanPartyDetailsQuery(lanParty);
        var handler = new GetLanPartyHandler(actorProvider, lanPartyDetailsQuery);
        var query = new GetLanPartyQuery(lanParty.Id);

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.IsFalse(result.IsError);
        Assert.AreSame(lanParty, result.Value.LanParty);
        CollectionAssert.AreEqual(participants, result.Value.LanParty.Participants.ToList());
    }
}
