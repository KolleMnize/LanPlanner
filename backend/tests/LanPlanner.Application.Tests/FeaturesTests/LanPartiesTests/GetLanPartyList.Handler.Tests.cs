using ErrorOr;
using LanPlanner.Application.Features.LanParties.GetLanPartyList;
using LanPlanner.Application.Tests.Fakes;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.FeaturesTests.LanPartiesTests;

[TestClass]
public class GetLanPartyListHandlerTests
{

    [TestMethod]
    public async Task Handle_ActorNotAuthenticated_ReturnsActorNotAuthenticatedAndDoesNotQueryList()
    {
        // Arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = UserErrors.ActorNotAuthenticated,
        };
        var lanPartyList = new FakeLanPartyListQuery();
        var query = new GetLanPartyListQuery();
        var handler = new GetLanPartyListHandler(actorProvider, lanPartyList);

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(0, lanPartyList.GetListCalls);
        Assert.AreEqual(UserErrors.ActorNotAuthenticated, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_ActorNotRegistered_ReturnsActorNotRegisteredAndDoesNotQueryList()
    {
        // Arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = UserErrors.ActorNotRegistered,
        };
        var lanPartyList = new FakeLanPartyListQuery();
        var query = new GetLanPartyListQuery();
        var handler = new GetLanPartyListHandler(actorProvider, lanPartyList);

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(0, lanPartyList.GetListCalls);
        Assert.AreEqual(UserErrors.ActorNotRegistered, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_GetListFails_ReturnsError()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var lanPartyList = new FakeLanPartyListQuery
        {
            GetListError = Error.Unexpected(),
        };
        var query = new GetLanPartyListQuery();
        var handler = new GetLanPartyListHandler(actorProvider, lanPartyList);

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(1, lanPartyList.GetListCalls);
        Assert.AreEqual(Error.Unexpected(), result.FirstError);
    }

    [TestMethod]
    public async Task Handle_Valid_PassesActorIdToListQuery()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;

        var lanPartyList = new FakeLanPartyListQuery();
        var query = new GetLanPartyListQuery();
        var handler = new GetLanPartyListHandler(actorProvider, lanPartyList);

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.IsFalse(result.IsError);
        Assert.AreEqual(1, lanPartyList.GetListCalls);
        Assert.AreEqual(actorId, lanPartyList.ReceivedActorId);
    }

    [TestMethod]
    public async Task Handle_Valid_ReturnsListItems()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();

        var lanPartyItem1 = new LanPartyListItemDto(
                    Guid.NewGuid(),
                    "LanParty1",
                    true,
                    true,
                    DateOnly.Parse("2024-01-01"),
                    DateOnly.Parse("2024-12-31"),
                    false);

        var lanPartyItem2 = new LanPartyListItemDto(
                    Guid.NewGuid(),
                    "LanParty2",
                    true,
                    false,
                    DateOnly.Parse("2024-01-01"),
                    DateOnly.Parse("2024-12-31"),
                    false);

        var lanPartyItem3 = new LanPartyListItemDto(
                    Guid.NewGuid(),
                    "LanParty3",
                    false,
                    false,
                    DateOnly.Parse("2024-01-01"),
                    DateOnly.Parse("2024-12-31"),
                    true);

        var lanPartiesItems = new[]{
            lanPartyItem1,
            lanPartyItem2,
            lanPartyItem3
            };

        var lanPartyList = new FakeLanPartyListQuery(lanPartiesItems);
        var query = new GetLanPartyListQuery();
        var handler = new GetLanPartyListHandler(actorProvider, lanPartyList);

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.IsFalse(result.IsError);
        Assert.AreEqual(1, lanPartyList.GetListCalls);
        CollectionAssert.AreEqual(lanPartiesItems, result.Value.LanParties.ToArray());
    }

    [TestMethod]
    public async Task Handle_EmptyList_ReturnsEmptyList()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var lanPartyList = new FakeLanPartyListQuery(Array.Empty<LanPartyListItemDto>());
        var query = new GetLanPartyListQuery();
        var handler = new GetLanPartyListHandler(actorProvider, lanPartyList);

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.IsFalse(result.IsError);
        Assert.AreEqual(1, lanPartyList.GetListCalls);
        Assert.HasCount(0, result.Value.LanParties);
    }

}
