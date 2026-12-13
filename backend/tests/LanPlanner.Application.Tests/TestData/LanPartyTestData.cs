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
}