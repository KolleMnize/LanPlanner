using ErrorOr;
using LanPlanner.Application.Features.Games.GetGameCatalog;
using LanPlanner.Application.Tests.Fakes;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.FeaturesTests.GamesTests;

[TestClass]
public class GetGameCatalogHandlerTests
{
    [TestMethod]
    public async Task Handle_ActorNotAuthenticated_ReturnsActorNotAuthenticatedAndDoesNotQueryCatalog()
    {
        // Arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = UserErrors.ActorNotAuthenticated,
        };
        var gameCatalog = new FakeGameCatalogQuery();
        var query = new GetGameCatalogQuery();
        var handler = new GetGameCatalogHandler(actorProvider, gameCatalog);

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(0, gameCatalog.GetCatalogCalls);
        Assert.AreEqual(UserErrors.ActorNotAuthenticated, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_ActorNotRegistered_ReturnsActorNotRegisteredAndDoesNotQueryCatalog()
    {
        // Arrange
        var actorProvider = new FakeActorProvider
        {
            ActorToReturn = UserErrors.ActorNotRegistered,
        };
        var gameCatalogQuery = new FakeGameCatalogQuery();
        var query = new GetGameCatalogQuery();
        var handler = new GetGameCatalogHandler(actorProvider, gameCatalogQuery);

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(0, gameCatalogQuery.GetCatalogCalls);
        Assert.AreEqual(UserErrors.ActorNotRegistered, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_GetCatalogFails_ReturnsError()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();

        var gameCatalog = new FakeGameCatalogQuery
        {
            GetCatalogError = Error.Unexpected(),
        };
        var query = new GetGameCatalogQuery();
        var handler = new GetGameCatalogHandler(actorProvider, gameCatalog);

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(0, gameCatalog.GetCatalogCalls);
        Assert.AreEqual(Error.Unexpected(), result.FirstError);
    }

    [TestMethod]
    public async Task Handle_Valid_PassesActorIdToCatalogQuery()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;
        var gameCatalog = new FakeGameCatalogQuery();
        var query = new GetGameCatalogQuery();
        var handler = new GetGameCatalogHandler(actorProvider, gameCatalog);

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.IsFalse(result.IsError);
        Assert.AreEqual(1, gameCatalog.GetCatalogCalls);
        Assert.AreEqual(actorId, gameCatalog.ReceivedActorId);
    }

    [TestMethod]
    public async Task Handle_Valid_ReturnsCatalogItems()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();

        var catalogItems = new[]
        {
            new GameCatalogItemDto(Guid.NewGuid(), "Game1", 1.4d, 4, 7, 10, true),
            new GameCatalogItemDto(Guid.NewGuid(), "Game2", 2.4d, 5, 8, 11, true),
            new GameCatalogItemDto(Guid.NewGuid(), "Game3", 3.4d, 6, 9, 12, false),
        };

        var gameCatalog = new FakeGameCatalogQuery(catalogItems);
        var query = new GetGameCatalogQuery();
        var handler = new GetGameCatalogHandler(actorProvider, gameCatalog);

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.IsFalse(result.IsError);
        Assert.AreEqual(1, gameCatalog.GetCatalogCalls);
        Assert.HasCount(3, result.Value.Games);
        Assert.HasCount(1, result.Value.Games.Where(g => g.Name == "Game1"));
        Assert.HasCount(1, result.Value.Games.Where(g => g.Name == "Game2"));
        Assert.HasCount(1, result.Value.Games.Where(g => g.Name == "Game3"));
        Assert.HasCount(2, result.Value.Games.Where(g => g.IsOwnedByMe));
    }

    [TestMethod]
    public async Task Handle_EmptyCatalog_ReturnsEmptyList()
    {
        // Arrange
        var actorProvider = new FakeActorProvider();
        var gameCatalog = new FakeGameCatalogQuery(Array.Empty<GameCatalogItemDto>());
        var query = new GetGameCatalogQuery();
        var handler = new GetGameCatalogHandler(actorProvider, gameCatalog);

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.IsFalse(result.IsError);
        Assert.AreEqual(1, gameCatalog.GetCatalogCalls);
        Assert.HasCount(0, result.Value.Games);
    }
}