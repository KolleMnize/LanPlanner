using ErrorOr;
using LanPlanner.Application.Features.LanParties.GetLanPartyRanking;
using LanPlanner.Application.Tests.Fakes;
using LanPlanner.Application.Tests.TestData;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.LanParties.Ranking;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.FeaturesTests.LanPartiesTests;

[TestClass]
public class GetLanPartyRankingHandlerTests
{
    [TestMethod]
    public async Task Handle_ActorNotAuthenticated_ReturnsActorNotAuthenticated()
    {
        // arrange
        var actorProvider = new FakeActorProvider()
        {
            ActorToReturn = UserErrors.ActorNotAuthenticated,
        };
        LanPartyId lanPartyId = LanPartyId.Create(Guid.NewGuid()).Value;
        var lanPartyRepository = new InMemoryLanPartyRepository();
        var entityList = new FakeRankingQuery();
        var query = new GetLanPartyRankingQuery(lanPartyId.Value);
        var handler = new GetLanPartyRankingHandler(actorProvider, lanPartyRepository, entityList);

        // act
        var result = await handler.Handle(query);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(0, entityList.GetEntriesCalls);
        Assert.AreEqual(UserErrors.ActorNotAuthenticated, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_ActorNotRegistered_ReturnsActorNotRegistered()
    {
        // arrange
        var actorProvider = new FakeActorProvider()
        {
            ActorToReturn = UserErrors.ActorNotRegistered,
        };
        LanPartyId lanPartyId = LanPartyId.Create(Guid.NewGuid()).Value;
        var lanPartyRepository = new InMemoryLanPartyRepository();
        var entityList = new FakeRankingQuery();
        var query = new GetLanPartyRankingQuery(lanPartyId.Value);
        var handler = new GetLanPartyRankingHandler(actorProvider, lanPartyRepository, entityList);

        // act
        var result = await handler.Handle(query);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(0, entityList.GetEntriesCalls);
        Assert.AreEqual(UserErrors.ActorNotRegistered, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_InvalidLanPartyId_ReturnsValidationError()
    {
        // arrange
        var actorProvider = new FakeActorProvider();
        var lanPartyRepository = new InMemoryLanPartyRepository();
        var entityList = new FakeRankingQuery();
        var query = new GetLanPartyRankingQuery(Guid.Empty);
        var handler = new GetLanPartyRankingHandler(actorProvider, lanPartyRepository, entityList);

        // act
        var result = await handler.Handle(query);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(0, entityList.GetEntriesCalls);
        Assert.AreEqual(LanPartyErrors.LanPartyIdCannotBeEmpty, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_LanPartyNotFound_ReturnsNotFound()
    {
        // arrange
        var actorProvider = new FakeActorProvider();
        LanPartyId lanPartyId = LanPartyId.Create(Guid.NewGuid()).Value;
        var lanPartyRepository = new InMemoryLanPartyRepository();
        var entityList = new FakeRankingQuery();
        var query = new GetLanPartyRankingQuery(lanPartyId.Value);
        var handler = new GetLanPartyRankingHandler(actorProvider, lanPartyRepository, entityList);

        // act
        var result = await handler.Handle(query);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(0, entityList.GetEntriesCalls);
        Assert.AreEqual(LanPartyErrors.NotFound, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_GetByIdFails_ReturnsError()
    {
        // arrange
        var actorProvider = new FakeActorProvider();
        LanPartyId lanPartyId = LanPartyId.Create(Guid.NewGuid()).Value;
        var lanPartyRepository = new InMemoryLanPartyRepository()
        {
            GetByIdError = Error.Unexpected()
        };
        var entityList = new FakeRankingQuery();
        var query = new GetLanPartyRankingQuery(lanPartyId.Value);
        var handler = new GetLanPartyRankingHandler(actorProvider, lanPartyRepository, entityList);

        // act
        var result = await handler.Handle(query);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(0, entityList.GetEntriesCalls);
        Assert.AreEqual(Error.Unexpected().Code, result.FirstError.Code);
    }

    [TestMethod]
    public async Task Handle_ActorNotParticipant_ReturnsNotAParticipant()
    {
        // arrange
        var actorProvider = new FakeActorProvider();

        var creatorId = UserId.New();
        var lanParty = LanPartyTestData.CreateLanParty(creatorId);
        var lanPartyRepository = new InMemoryLanPartyRepository([lanParty]);
        var entityList = new FakeRankingQuery();
        var query = new GetLanPartyRankingQuery(lanParty.Id.Value);
        var handler = new GetLanPartyRankingHandler(actorProvider, lanPartyRepository, entityList);

        // act
        var result = await handler.Handle(query);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(0, entityList.GetEntriesCalls);
        Assert.AreEqual(LanPartyErrors.NotAParticipant, result.FirstError);
    }

    [TestMethod]
    public async Task Handle_QueryFails_ReturnsError()
    {
        // arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;

        var creatorId = UserId.New();
        var lanParty = LanPartyTestData.CreateLanPartyWithParticipant(creatorId, actorId);
        var lanPartyRepository = new InMemoryLanPartyRepository([lanParty]);

        var entityList = new FakeRankingQuery()
        {
            GetEntriesError = Error.Unexpected()
        };

        var query = new GetLanPartyRankingQuery(lanParty.Id.Value);
        var handler = new GetLanPartyRankingHandler(actorProvider, lanPartyRepository, entityList);

        // act
        var result = await handler.Handle(query);

        // assert
        Assert.IsTrue(result.IsError);
        Assert.AreEqual(1, entityList.GetEntriesCalls);
        Assert.AreEqual(Error.Unexpected().Code, result.FirstError.Code);
    }

    [TestMethod]
    public async Task Handle_Participant_ReturnsEntriesSortedByRanking()
    {
        // arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;

        var creatorId = UserId.New();
        var lanParty = LanPartyTestData.CreateLanPartyWithParticipant(creatorId, actorId);
        var lanPartyRepository = new InMemoryLanPartyRepository([lanParty]);

        // score 4, in library
        var rankedFirst = new RankingEntry(
            GameModeId.Create(Guid.Parse($"00000000-0000-0000-0000-000000000001")).Value,
            "Game 1",
            "Mode 1",
            4.5,
            10,
            5,
            8,
            7,
            3,
            2,
            VoteDirection.Up,
            true
        );
        // score -4
        var rankedThird = new RankingEntry(
            GameModeId.Create(Guid.Parse($"00000000-0000-0000-0000-000000000002")).Value,
            "Game 2",
            null,
            3,
            20,
            5,
            8,
            5,
            9,
            6,
            VoteDirection.Down,
            true
        );
        // score 4, not in library
        var rankedSecond = new RankingEntry(
            GameModeId.Create(Guid.Parse($"00000000-0000-0000-0000-000000000003")).Value,
            null,
            null,
            null,
            10,
            5,
            8,
            7,
            3,
            2,
            null,
            false
        );

        var entityList = new FakeRankingQuery(rankedThird, rankedSecond, rankedFirst);
        var query = new GetLanPartyRankingQuery(lanParty.Id.Value);
        var handler = new GetLanPartyRankingHandler(actorProvider, lanPartyRepository, entityList);

        // act
        var result = await handler.Handle(query);

        // assert
        Assert.IsFalse(result.IsError);
        Assert.AreEqual(1, entityList.GetEntriesCalls);

        var expectedOrder = new[] { rankedFirst, rankedSecond, rankedThird }
            .Select(RankingEntryDtoMapper.RankingEntryToRankingEntryDto)
            .ToArray();

        CollectionAssert.AreEqual(expectedOrder, result.Value.Entries.ToArray());
    }

    [TestMethod]
    public async Task Handle_Participant_MapsEntryToDto()
    {
        // arrange
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;

        var lanParty = LanPartyTestData.CreateLanPartyWithParticipant(UserId.New(), actorId);
        var lanPartyRepository = new InMemoryLanPartyRepository([lanParty]);

        var upVotedGameModeId = GameModeId.Create(Guid.Parse($"00000000-0000-0000-0000-000000000001")).Value;
        var upVotedEntry = new RankingEntry(
            upVotedGameModeId,
            "Game 1",
            "Mode 1",
            4.5,
            10,
            5,
            8,
            7,
            3,
            2,
            VoteDirection.Up,
            true
        );

        var downVotedGameModeId = GameModeId.Create(Guid.Parse($"00000000-0000-0000-0000-000000000002")).Value;
        var downVotedEntry = new RankingEntry(
            downVotedGameModeId,
            null,
            null,
            null,
            10,
            5,
            8,
            7,
            3,
            2,
            VoteDirection.Down,
            false
        );

        var notVotedGameModeId = GameModeId.Create(Guid.Parse($"00000000-0000-0000-0000-000000000003")).Value;
        var notVotedEntry = new RankingEntry(
            notVotedGameModeId,
            null,
            null,
            null,
            10,
            5,
            8,
            7,
            3,
            2,
            null,
            false
        );

        var entityList = new FakeRankingQuery([upVotedEntry, downVotedEntry, notVotedEntry]);
        var query = new GetLanPartyRankingQuery(lanParty.Id.Value);
        var handler = new GetLanPartyRankingHandler(actorProvider, lanPartyRepository, entityList);

        // act
        var result = await handler.Handle(query);

        // assert
        Assert.IsFalse(result.IsError);
        Assert.AreEqual(1, entityList.GetEntriesCalls);

        RankingEntryDto[] expectedDtos =
        [
            new RankingEntryDto(
                upVotedGameModeId.Value,
                "Game 1",
                "Mode 1",
                4.5,
                10,
                5,
                8,
                7,
                3,
                4,
                true,
                2,
                0,
                true
            ),
            new RankingEntryDto(
                downVotedGameModeId.Value,
                null,
                null,
                null,
                10,
                5,
                8,
                7,
                3,
                4,
                false,
                2,
                1,
                false
            ),
            new RankingEntryDto(
                notVotedGameModeId.Value,
                null,
                null,
                null,
                10,
                5,
                8,
                7,
                3,
                4,
                false,
                2,
                null,
                false
            )
        ];

        Assert.IsFalse(result.IsError);
        Assert.AreEqual(1, entityList.GetEntriesCalls);
        CollectionAssert.AreEqual(expectedDtos, result.Value.Entries.ToArray());
    }

    [TestMethod]
    public async Task Handle_NoProposals_ReturnsEmptyList()
    {
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;

        var lanParty = LanPartyTestData.CreateLanPartyWithParticipant(UserId.New(), actorId);
        var lanPartyRepository = new InMemoryLanPartyRepository([lanParty]);

        var entityList = new FakeRankingQuery([]);
        var query = new GetLanPartyRankingQuery(lanParty.Id.Value);
        var handler = new GetLanPartyRankingHandler(actorProvider, lanPartyRepository, entityList);

        // act
        var result = await handler.Handle(query);

        // assert
        Assert.IsFalse(result.IsError);
        Assert.AreEqual(1, entityList.GetEntriesCalls);
        Assert.IsEmpty(result.Value.Entries);
    }

    [TestMethod]
    public async Task Handle_Valid_PassesActorIdToRankingQuery()
    {
        var actorProvider = new FakeActorProvider();
        var actorId = actorProvider.ActorToReturn.Value.UserId;

        var lanParty = LanPartyTestData.CreateLanPartyWithParticipant(UserId.New(), actorId);
        var lanPartyRepository = new InMemoryLanPartyRepository([lanParty]);

        var entityList = new FakeRankingQuery([]);
        var query = new GetLanPartyRankingQuery(lanParty.Id.Value);
        var handler = new GetLanPartyRankingHandler(actorProvider, lanPartyRepository, entityList);

        var result = await handler.Handle(query);

        Assert.AreEqual(actorId, entityList.ReceivedActorId);
    }
}
