using LanPlanner.Domain.LanParties;
using LanPlanner.Domain.LanParties.Events;
using LanPlanner.Domain.Users;

namespace LanPlanner.Domain.Tests.LanPartiesTests;

public partial class LanPartyAggregateTests
{
    [TestMethod]
    public void ChangeDetails_Valid_UpdatesNameStartEnd()
    {
        var creator = UserId.Create(Guid.NewGuid()).Value;
        var lanParty = LanPartyTestData.CreateMockedLanParty(creator);

        var newName = LanPartyName.Create("New Name").Value;
        var newStart = DateOnly.FromDateTime(DateTime.Now.AddDays(20));
        var newEnd = DateOnly.FromDateTime(DateTime.Now.AddDays(21));
        var result = lanParty.ChangeDetails(creator, newName, newStart, newEnd);

        Assert.IsFalse(result.IsError);
        Assert.AreEqual("New Name", lanParty.Name.Value);
        Assert.AreEqual(newStart, lanParty.Start);
        Assert.AreEqual(newEnd, lanParty.End);
        Assert.IsTrue(lanParty.DomainEvents[0] is LanPartyDetailsChanged ld && ld.Name == newName.Value && ld.Start == newStart && ld.End == newEnd);
    }

    [TestMethod]
    public void ChangeDetails_ParticipantNotModerator_ReturnsNotModerator()
    {
        var creator = UserId.Create(Guid.NewGuid()).Value;
        var participant = UserId.Create(Guid.NewGuid()).Value;
        var lanParty = LanPartyTestData.CreateMockedLanPartyWithParticipant(creator, participant);

        var newName = LanPartyName.Create("New Name").Value;
        var newStart = DateOnly.FromDateTime(DateTime.Now.AddDays(20));
        var newEnd = DateOnly.FromDateTime(DateTime.Now.AddDays(21));
        var result = lanParty.ChangeDetails(participant, newName, newStart, newEnd);

        LanPartyAssert.FailedWith(result, lanParty, LanPartyErrors.NotAModerator);
    }

    [TestMethod]
    public void ChangeDetails_Ended_ReturnsEnded()
    {
        var creator = UserId.Create(Guid.NewGuid()).Value;
        var lanParty = LanPartyTestData.CreateMockedLanPartyEnded(creator);

        var newName = LanPartyName.Create("New Name").Value;
        var newStart = DateOnly.FromDateTime(DateTime.Now.AddDays(20));
        var newEnd = DateOnly.FromDateTime(DateTime.Now.AddDays(21));
        var result = lanParty.ChangeDetails(creator, newName, newStart, newEnd);

        LanPartyAssert.FailedWith(result, lanParty, LanPartyErrors.Ended);
    }

    [TestMethod]
    public void ChangeDetails_EndBeforeStart_ReturnsEndBeforeStart()
    {
        var creator = UserId.Create(Guid.NewGuid()).Value;
        var lanParty = LanPartyTestData.CreateMockedLanParty(creator);

        var newName = LanPartyName.Create("New Name").Value;
        var newStart = DateOnly.FromDateTime(DateTime.Now.AddDays(20));
        var newEnd = DateOnly.FromDateTime(DateTime.Now.AddDays(19));
        var result = lanParty.ChangeDetails(creator, newName, newStart, newEnd);

        LanPartyAssert.FailedWith(result, lanParty, LanPartyErrors.EndBeforeStart);
    }

    [TestMethod]
    public void ChangeDetails_Invalid_KeepsOldDataAndRaisesNoEvent()
    {
        var creator = UserId.Create(Guid.NewGuid()).Value;
        var lanParty = LanPartyTestData.CreateMockedLanParty(creator);

        var oldName = lanParty.Name.Value;
        var oldStart = lanParty.Start;
        var oldEnd = lanParty.End;

        var newName = LanPartyName.Create("ValidName").Value;
        var newStart = DateOnly.FromDateTime(DateTime.Now.AddDays(20));
        var newEnd = DateOnly.FromDateTime(DateTime.Now.AddDays(19));
        var result = lanParty.ChangeDetails(creator, newName, newStart, newEnd);

        LanPartyAssert.FailedWith(result, lanParty, LanPartyErrors.EndBeforeStart);
        Assert.AreEqual(oldName, lanParty.Name.Value);
        Assert.AreEqual(oldStart, lanParty.Start);
        Assert.AreEqual(oldEnd, lanParty.End);
    }
}