using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.LanParties.Events;
using LanPlanner.Domain.Users;

namespace LanPlanner.Domain.Tests.LanPartiesTests;

public partial class LanPartyAggregateTests
{
    [TestMethod]
    public void RemoveVote_Valid_RemovesVoteAndRaisesEvent()
    {
        var creator = UserId.Create(Guid.NewGuid()).Value;
        var gameMode = GameModeId.Create(Guid.NewGuid()).Value;
        var lanParty = LanPartyTestData.CreateMockedLanPartyWithProposalAndVote(creator, gameMode, VoteDirection.Up);

        var result = lanParty.RemoveVote(creator, gameMode);

        Assert.IsFalse(result.IsError);
        Assert.IsNull(lanParty.GetVote(creator, gameMode));
        Assert.IsTrue(lanParty.DomainEvents[0] is VoteRemoved vr && vr.GameModeId == gameMode && vr.UserId == creator && vr.RemovedDirection == VoteDirection.Up);
    }

    [TestMethod]
    public void RemoveVote_VotingClosed_ReturnsVotingNotOpen()
    {
        var creator = UserId.Create(Guid.NewGuid()).Value;
        var gameMode = GameModeId.Create(Guid.NewGuid()).Value;
        var lanParty = LanPartyTestData.CreateMockedLanPartyWithProposalAndVoteWithClosedVoting(creator, gameMode, VoteDirection.Up);

        var result = lanParty.RemoveVote(creator, gameMode);

        LanPartyAssert.FailedWith(result, lanParty, LanPartyErrors.VotingNotOpen);
    }

    [TestMethod]
    public void RemoveVote_NotVoted_ReturnsNotVoted()
    {
        var creator = UserId.Create(Guid.NewGuid()).Value;
        var gameMode = GameModeId.Create(Guid.NewGuid()).Value;
        var lanParty = LanPartyTestData.CreateMockedLanPartyWithProposal(creator, gameMode);

        var result = lanParty.RemoveVote(creator, gameMode);

        LanPartyAssert.FailedWith(result, lanParty, LanPartyErrors.NotVoted);
    }

    [TestMethod]
    public void RemoveVote_NotProposed_ReturnsGameModeNotProposed()
    {
        var creator = UserId.Create(Guid.NewGuid()).Value;
        var gameMode = GameModeId.Create(Guid.NewGuid()).Value;
        var lanParty = LanPartyTestData.CreateMockedLanParty(creator);

        var result = lanParty.RemoveVote(creator, gameMode);

        LanPartyAssert.FailedWith(result, lanParty, LanPartyErrors.GameModeNotProposed);
    }

    [TestMethod]
    public void RemoveVote_OtherUsersVoteUnchanged()
    {
        var creator = UserId.Create(Guid.NewGuid()).Value;
        var otherUser = UserId.Create(Guid.NewGuid()).Value;
        var gameMode = GameModeId.Create(Guid.NewGuid()).Value;
        var lanParty = LanPartyTestData.CreateMockedLanPartyWithProposalAndVote(creator, gameMode, VoteDirection.Up);
        lanParty.Join(otherUser);
        lanParty.CastVote(otherUser, gameMode, VoteDirection.Down);
        lanParty.ClearDomainEvents();

        var result = lanParty.RemoveVote(creator, gameMode);

        Assert.IsFalse(result.IsError);
        Assert.IsNull(lanParty.GetVote(creator, gameMode));
        Assert.AreEqual(VoteDirection.Down, lanParty.GetVote(otherUser, gameMode));
        Assert.IsTrue(lanParty.DomainEvents[0] is VoteRemoved vr && vr.GameModeId == gameMode && vr.UserId == creator && vr.RemovedDirection == VoteDirection.Up);
    }

    [TestMethod]
    public void RemoveVote_ThenCastVoteAgain_Succeeds()
    {
        var creator = UserId.Create(Guid.NewGuid()).Value;
        var gameMode = GameModeId.Create(Guid.NewGuid()).Value;
        var lanParty = LanPartyTestData.CreateMockedLanPartyWithProposalAndVote(creator, gameMode, VoteDirection.Up);

        var removeResult = lanParty.RemoveVote(creator, gameMode);
        var castResult = lanParty.CastVote(creator, gameMode, VoteDirection.Down);

        Assert.IsFalse(removeResult.IsError);
        Assert.IsFalse(castResult.IsError);
        Assert.AreEqual(VoteDirection.Down, lanParty.GetVote(creator, gameMode));
        Assert.IsTrue(lanParty.DomainEvents[0] is VoteRemoved vr && vr.GameModeId == gameMode && vr.UserId == creator && vr.RemovedDirection == VoteDirection.Up);
        Assert.IsTrue(lanParty.DomainEvents[1] is GameModeDownvoted gu && gu.GameModeId == gameMode && gu.UserId == creator);
    }

    [TestMethod]
    public void RemoveVote_NotParticipant_ReturnsNotAParticipant()
    {
        var creator = UserId.Create(Guid.NewGuid()).Value;
        var outsider = UserId.Create(Guid.NewGuid()).Value;
        var gameMode = GameModeId.Create(Guid.NewGuid()).Value;
        var lanParty = LanPartyTestData.CreateMockedLanPartyWithProposalAndVote(creator, gameMode, VoteDirection.Up);

        var result = lanParty.RemoveVote(outsider, gameMode);

        LanPartyAssert.FailedWith(result, lanParty, LanPartyErrors.NotAParticipant);
        Assert.AreEqual(VoteDirection.Up, lanParty.GetVote(creator, gameMode));
    }
}
