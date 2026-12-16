using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.Users;

namespace LanPlanner.Application.Tests.TestData;

public static class LanPartyTestData
{
    public static LanParty CreateLanParty(
        UserId creator,
        string name = "Winter-LAN",
        DateOnly? start = null,
        DateOnly? end = null)
    {
        LanPartyId id = LanPartyId.New();
        LanPartyName lanPartyName = LanPartyName.Create(name).Value;

        var startCleared = start ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var endCleared = end ?? startCleared.AddDays(2);
        return LanParty.Create(
            id,
            creator,
            lanPartyName,
            startCleared,
            endCleared
        ).Value;
    }

    public static LanParty CreateEndedLanParty(UserId creator)
    {
        LanParty lanparty = CreateLanParty(creator);
        var votingClosed = lanparty.CloseVoting(creator);
        if (votingClosed.IsError)
            throw new InvalidOperationException("Failed to close voting");

        var ended = lanparty.EndParty(creator);
        if (ended.IsError)
            throw new InvalidOperationException("Failed to end party");

        return lanparty;
    }

    public static LanParty CreateLanPartyWithClosedVoting(UserId creator)
    {
        LanParty lanParty = CreateLanParty(creator);
        var closed = lanParty.CloseVoting(creator);
        if (closed.IsError)
            throw new InvalidOperationException("Failed to close voting");

        return lanParty;
    }

    public static LanParty CreateLanPartyWithParticipant(UserId creator, UserId participant)
    {
        LanParty lanParty = CreateLanParty(creator);
        var joined = lanParty.Join(participant);
        if (joined.IsError)
            throw new InvalidOperationException("Failed to join party");

        return lanParty;
    }

    public static LanParty CreateLanPartyWithModerator(UserId creator, UserId moderator)
    {
        LanParty lanParty = CreateLanPartyWithParticipant(creator, moderator);
        var appointed = lanParty.AppointModerator(creator, moderator);
        if (appointed.IsError)
            throw new InvalidOperationException("Failed to appoint moderator");

        return lanParty;
    }

    public static LanParty CreateLanPartyWithProposal(UserId creator, GameModeId gameModeId)
    {
        LanParty lanParty = CreateLanParty(creator);
        var proposed = lanParty.Propose(creator, gameModeId);
        if (proposed.IsError)
            throw new InvalidOperationException("Failed to propose game mode");

        return lanParty;
    }

    public static LanParty CreateLanPartyWithProposalAndClosedVoting(UserId creator, GameModeId gameModeId)
    {
        LanParty lanParty = CreateLanPartyWithProposal(creator, gameModeId);
        var closed = lanParty.CloseVoting(creator);
        if (closed.IsError)
            throw new InvalidOperationException("Failed to close voting");

        return lanParty;
    }

    public static LanParty CreateLanPartyWithVote(UserId creator, GameModeId gameModeId, VoteDirection direction)
    {
        LanParty lanParty = CreateLanPartyWithProposal(creator, gameModeId);
        var voted = lanParty.CastVote(creator, gameModeId, direction);
        if (voted.IsError)
            throw new InvalidOperationException("Failed to cast vote");

        return lanParty;
    }

    public static LanParty CreateLanPartyWithVoteAndClosedVoting(UserId creator, GameModeId gameModeId, VoteDirection direction)
    {
        LanParty lanParty = CreateLanPartyWithVote(creator, gameModeId, direction);
        var closed = lanParty.CloseVoting(creator);
        if (closed.IsError)
            throw new InvalidOperationException("Failed to close voting");

        return lanParty;
    }

    public static LanParty CreateLanPartyWithVeto(UserId creator, GameModeId gameModeId)
    {
        LanParty lanParty = CreateLanPartyWithProposal(creator, gameModeId);
        var vetoed = lanParty.CastVeto(creator, gameModeId);
        if (vetoed.IsError)
            throw new InvalidOperationException("Failed to cast veto");

        return lanParty;
    }

    public static LanParty CreateLanPartyWithVetoAndClosedVoting(UserId creator, GameModeId gameModeId)
    {
        LanParty lanParty = CreateLanPartyWithVeto(creator, gameModeId);
        var closed = lanParty.CloseVoting(creator);
        if (closed.IsError)
            throw new InvalidOperationException("Failed to close voting");

        return lanParty;
    }
}
