using ErrorOr;
using LanPlanner.Application.Features.LanParties.CheckLanPartyLiveAccess;
using LanPlanner.Application.Tests.Fakes;
using LanPlanner.Application.Tests.TestData;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.FeaturesTests.LanPartiesTests;

[TestClass]
public class CheckLanPartyLiveAccessHandlerTests
{
    [TestMethod]
    public async Task Handle_ActorNotAuthenticated_ReturnsActorNotAuthenticated()
    {
        //arrange
        var actorProvider = new FakeActorProvider { ActorToReturn = UserErrors.ActorNotAuthenticated };
        var lanPartyRepo = new InMemoryLanPartyRepository();
        var handler = new CheckLanPartyLiveAccessHandler(actorProvider, lanPartyRepo);
        var query = new CheckLanPartyLiveAccessQuery(Guid.NewGuid());

        //act
        var result = await handler.Handle(query);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotAuthenticated, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_ActorNotRegistered_ReturnsActorNotRegistered()
    {
        //arrange
        var actorProvider = new FakeActorProvider { ActorToReturn = UserErrors.ActorNotRegistered };
        var lanPartyRepo = new InMemoryLanPartyRepository();
        var handler = new CheckLanPartyLiveAccessHandler(actorProvider, lanPartyRepo);
        var query = new CheckLanPartyLiveAccessQuery(Guid.NewGuid());

        //act
        var result = await handler.Handle(query);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.ActorNotRegistered, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_EmptyLanPartyId_ReturnsLanPartyIdCannotBeEmpty()
    {
        //arrange
        var actorProvider = new FakeActorProvider();
        var lanPartyRepo = new InMemoryLanPartyRepository();
        var handler = new CheckLanPartyLiveAccessHandler(actorProvider, lanPartyRepo);
        var query = new CheckLanPartyLiveAccessQuery(Guid.Empty);

        //act
        var result = await handler.Handle(query);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(LanPartyErrors.LanPartyIdCannotBeEmpty, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_LanPartyNotFound_ReturnsLanPartyNotFound()
    {
        //arrange
        var actorProvider = new FakeActorProvider();
        var lanPartyRepo = new InMemoryLanPartyRepository();
        var handler = new CheckLanPartyLiveAccessHandler(actorProvider, lanPartyRepo);
        var query = new CheckLanPartyLiveAccessQuery(Guid.NewGuid());

        //act
        var result = await handler.Handle(query);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(LanPartyErrors.NotFound, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_GetByIdFails_ReturnsError()
    {
        //arrange
        var actorProvider = new FakeActorProvider();
        var creatorId = UserId.New();
        var lanParty = LanPartyTestData.CreateLanParty(creatorId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty) { GetByIdError = Error.Unexpected() };
        var handler = new CheckLanPartyLiveAccessHandler(actorProvider, lanPartyRepo);
        var query = new CheckLanPartyLiveAccessQuery(lanParty.Id.Value);

        //act
        var result = await handler.Handle(query);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(Error.Unexpected(), result.FirstError);
    }

    [TestMethod]
    public async Task Handle_ActorNotParticipant_ReturnsNotAParticipant()
    {
        //arrange
        var actorProvider = new FakeActorProvider();
        var creatorId = UserId.New();
        var lanParty = LanPartyTestData.CreateLanParty(creatorId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var handler = new CheckLanPartyLiveAccessHandler(actorProvider, lanPartyRepo);
        var query = new CheckLanPartyLiveAccessQuery(lanParty.Id.Value);

        //act
        var result = await handler.Handle(query);

        //assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(LanPartyErrors.NotAParticipant, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_ActorIsParticipant_ReturnsSuccess()
    {
        //arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var creatorId = UserId.New();
        var lanParty = LanPartyTestData.CreateLanPartyWithParticipant(creatorId, actorId);
        var lanPartyRepo = new InMemoryLanPartyRepository(lanParty);
        var handler = new CheckLanPartyLiveAccessHandler(actorProvider, lanPartyRepo);
        var query = new CheckLanPartyLiveAccessQuery(lanParty.Id.Value);

        //act
        var result = await handler.Handle(query);

        //assert
        Assert.IsFalse(result.IsError);
    }
}
