using ErrorOr;
using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace LanPlanner.Infrastructure.Tests.Persistence;

public partial class LanPlannerDbContextTests
{
    [TestMethod]
    public void ApplyLanPartyChanges_ParticipantJoined_LanPartyStaysUnchanged()
    {
        // arrange
        using var context = CreateContext();

        var lanParty = TestData.LanPartyTestData.CreateLanParty(UserId.New());
        context.Attach(lanParty);
        Success join = lanParty.Join(UserId.New()).Value;

        // act
        context.ApplyLanPartyChanges();

        // assert
        var entry = context.Entry(lanParty);
        Assert.AreEqual(EntityState.Unchanged, entry.State);
    }

    [TestMethod]
    public void ApplyLanPartyChanges_ParticipantLeft_LanPartyStaysUnchanged()
    {
        // arrange
        using var context = CreateContext();

        LanParty lanParty = TestData.LanPartyTestData.CreateLanParty(UserId.New());
        UserId participant = UserId.New();
        Success join = lanParty.Join(participant).Value;
        context.Attach(lanParty);
        Success leave = lanParty.Leave(participant).Value;

        // act
        context.ApplyLanPartyChanges();

        // assert
        var entry = context.Entry(lanParty);
        Assert.AreEqual(EntityState.Unchanged, entry.State);
    }

    [TestMethod]
    public void ApplyLanPartyChanges_ModeratorAppointed_LanPartyModified()
    {
        // arrange
        using var context = CreateContext();

        UserId creator = UserId.New();
        LanParty lanParty = TestData.LanPartyTestData.CreateLanParty(creator);
        UserId participant = UserId.New();
        Success join = lanParty.Join(participant).Value;
        context.Attach(lanParty);
        Success appointResult = lanParty.AppointModerator(creator, participant).Value;

        // act
        context.ApplyLanPartyChanges();

        // assert
        var entry = context.Entry(lanParty);
        Assert.AreEqual(EntityState.Modified, entry.State);
    }

    [TestMethod]
    public void ApplyLanPartyChanges_ModeratorDismissed_LanPartyModified()
    {
        // arrange
        using var context = CreateContext();

        UserId creator = UserId.New();
        LanParty lanParty = TestData.LanPartyTestData.CreateLanParty(creator);
        UserId participant = UserId.New();
        Success join = lanParty.Join(participant).Value;
        Success appointResult = lanParty.AppointModerator(creator, participant).Value;
        context.Attach(lanParty);
        Success dismissResult = lanParty.DismissModerator(creator, participant).Value;

        // act
        context.ApplyLanPartyChanges();

        // assert
        var entry = context.Entry(lanParty);
        Assert.AreEqual(EntityState.Modified, entry.State);
    }

    [TestMethod]
    public void ApplyLanPartyChanges_ModeratorLeft_LanPartyModified()
    {
        // arrange
        using var context = CreateContext();

        UserId creator = UserId.New();
        LanParty lanParty = TestData.LanPartyTestData.CreateLanParty(creator);
        UserId participant = UserId.New();
        Success join = lanParty.Join(participant).Value;
        Success appointResult = lanParty.AppointModerator(creator, participant).Value;
        context.Attach(lanParty);
        Success leave = lanParty.Leave(participant).Value;

        // act
        context.ApplyLanPartyChanges();

        // assert
        var entry = context.Entry(lanParty);
        Assert.AreEqual(EntityState.Modified, entry.State);
    }

    [TestMethod]
    public void ApplyLanPartyChanges_VoteCast_LanPartyStaysUnchanged()
    {
        // arrange
        using var context = CreateContext();

        UserId creator = UserId.New();
        LanParty lanParty = TestData.LanPartyTestData.CreateLanParty(creator);
        GameModeId gameModeId = GameModeId.Create(Guid.NewGuid()).Value;
        Success propose = lanParty.Propose(creator, gameModeId).Value;
        context.Attach(lanParty);
        Success vote = lanParty.CastVote(creator, gameModeId, VoteDirection.Up).Value;

        // act
        context.ApplyLanPartyChanges();

        // assert
        var entry = context.Entry(lanParty);
        Assert.AreEqual(EntityState.Unchanged, entry.State);
    }

    [TestMethod]
    public void ApplyLanPartyChanges_VetoCast_LanPartyStaysUnchanged()
    {
        // arrange
        using var context = CreateContext();

        UserId creator = UserId.New();
        LanParty lanParty = TestData.LanPartyTestData.CreateLanParty(creator);
        GameModeId gameModeId = GameModeId.Create(Guid.NewGuid()).Value;
        Success propose = lanParty.Propose(creator, gameModeId).Value;
        context.Attach(lanParty);
        Success veto = lanParty.CastVeto(creator, gameModeId).Value;

        // act
        context.ApplyLanPartyChanges();

        // assert
        var entry = context.Entry(lanParty);
        Assert.AreEqual(EntityState.Unchanged, entry.State);
    }

    [TestMethod]
    public void ApplyLanPartyChanges_ProposalAdded_LanPartyModified()
    {
        // arrange
        using var context = CreateContext();

        UserId creator = UserId.New();
        LanParty lanParty = TestData.LanPartyTestData.CreateLanParty(creator);
        GameModeId gameModeId = GameModeId.Create(Guid.NewGuid()).Value;
        context.Attach(lanParty);
        Success propose = lanParty.Propose(creator, gameModeId).Value;

        // act
        context.ApplyLanPartyChanges();

        // assert
        var entry = context.Entry(lanParty);
        Assert.AreEqual(EntityState.Modified, entry.State);
    }

    [TestMethod]
    public void ApplyLanPartyChanges_ProposalRemoved_LanPartyModified()
    {
        // arrange
        using var context = CreateContext();

        UserId creator = UserId.New();
        LanParty lanParty = TestData.LanPartyTestData.CreateLanParty(creator);
        GameModeId gameModeId = GameModeId.Create(Guid.NewGuid()).Value;
        Success propose = lanParty.Propose(creator, gameModeId).Value;
        context.Attach(lanParty);
        Success remove = lanParty.RemoveProposal(creator, gameModeId).Value;

        // act
        context.ApplyLanPartyChanges();

        // assert
        var entry = context.Entry(lanParty);
        Assert.AreEqual(EntityState.Modified, entry.State);
    }

    [TestMethod]
    public void ChangeTracker_ParticipantRemovedFromLanParty_ParticipantDeleted()
    {
        // arrange
        using var context = CreateContext();

        UserId creator = UserId.New();
        LanParty lanParty = TestData.LanPartyTestData.CreateLanParty(creator);
        UserId participantId = UserId.New();
        Success join = lanParty.Join(participantId).Value;
        context.Attach(lanParty);
        Success leave = lanParty.Leave(participantId).Value;

        // act
        context.ApplyLanPartyChanges();

        // assert
        var entry = context.ChangeTracker.Entries<Participant>()
            .Single(e => e.Entity.UserId == participantId);
        Assert.AreEqual(EntityState.Deleted, entry.State);
    }
}