using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.Users;

namespace LanPlanner.Domain.Tests.LanPartiesTests;

internal static class LanPartyTestData
{
    public static readonly DateOnly Start = new(2026, 11, 6);
    public static readonly DateOnly End = new(2026, 11, 8);

    internal static LanParty CreateMockedLanParty(UserId moderator)
    {
        var id = LanPartyId.Create(Guid.NewGuid()).Value;
        var creator = moderator;
        var name = LanPartyName.Create("Mocked Lan Party").Value;
        var start = Start;
        var end = End;
        var party = LanParty.Create(id, creator, name, start, end).Value;
        party.ClearDomainEvents();
        return party;
    }

    internal static LanParty CreateMockedLanPartyWithParticipant(UserId moderator, UserId participant)
    {
        var id = LanPartyId.Create(Guid.NewGuid()).Value;
        var creator = moderator;
        var name = LanPartyName.Create("Mocked Lan Party").Value;
        var start = Start;
        var end = End;
        var party = LanParty.Create(id, creator, name, start, end).Value;
        party.Join(participant);
        party.ClearDomainEvents();
        return party;
    }

    internal static LanParty CreateMockedLanPartyWithTwoModerators(UserId moderator, UserId secondModerator)
    {
        var id = LanPartyId.Create(Guid.NewGuid()).Value;
        var creator = moderator;
        var name = LanPartyName.Create("Mocked Lan Party").Value;
        var start = Start;
        var end = End;
        var party = LanParty.Create(id, creator, name, start, end).Value;
        party.Join(secondModerator);
        party.AppointModerator(moderator, secondModerator);
        party.ClearDomainEvents();
        return party;
    }

    internal static LanParty CreateMockedLanPartyWithVotingClosed(UserId moderator)
    {
        var party = CreateMockedLanParty(moderator);
        party.CloseVoting(moderator);
        party.ClearDomainEvents();
        return party;
    }

    internal static LanParty CreateMockedLanPartyEnded(UserId moderator)
    {
        var party = CreateMockedLanPartyWithVotingClosed(moderator);

        party.EndParty(moderator);
        party.ClearDomainEvents();
        return party;
    }

    internal static LanParty CreateMockedLanPartyWithProposal(UserId moderator, GameModeId proposal)
    {
        var party = CreateMockedLanParty(moderator);
        party.Propose(moderator, proposal);
        party.ClearDomainEvents();
        return party;
    }

    internal static LanParty CreateMockedLanPartyWithProposalAndVote(UserId moderator, GameModeId proposal, VoteDirection voteDirection)
    {
        var party = CreateMockedLanPartyWithProposal(moderator, proposal);
        party.CastVote(moderator, proposal, voteDirection);
        party.ClearDomainEvents();
        return party;
    }
    internal static LanParty CreateMockedLanPartyWithProposalWhichEnded(UserId moderator, GameModeId proposal)
    {
        var party = CreateMockedLanParty(moderator);
        party.Propose(moderator, proposal);
        party.CloseVoting(moderator);
        party.EndParty(moderator);
        party.ClearDomainEvents();
        return party;
    }

    internal static LanParty CreateMockedLanPartyWithProposalAndVoteWithClosedVoting(UserId moderator, GameModeId proposal, VoteDirection voteDirection)
    {
        var party = CreateMockedLanPartyWithProposalAndVote(moderator, proposal, voteDirection);
        party.CloseVoting(moderator);
        party.ClearDomainEvents();
        return party;
    }
}