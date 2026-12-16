using LanPlanner.Domain.LanParties;

namespace LanPlanner.Domain.Tests.LanPartiesTests;

[TestClass]
public partial class VoteDirectionValueObjectTests
{
    [TestMethod]
    public void Create_Zero_ReturnsUp()
    {
        var result = VoteDirection.Create(0);

        Assert.IsFalse(result.IsError);
        Assert.AreEqual(VoteDirection.Up, result.Value);
    }

    [TestMethod]
    public void Create_One_ReturnsDown()
    {
        var result = VoteDirection.Create(1);

        Assert.IsFalse(result.IsError);
        Assert.AreEqual(VoteDirection.Down, result.Value);
    }

    [TestMethod]
    public void Create_Null_ReturnsInvalidVoteDirection()
    {
        var result = VoteDirection.Create(null);

        Assert.IsTrue(result.IsError);
        Assert.AreEqual(LanPartyErrors.InvalidVoteDirection, result.FirstError);
    }

    [TestMethod]
    [DataRow(-1)]
    [DataRow(2)]
    [DataRow(5)]
    public void Create_UndefinedValue_ReturnsInvalidVoteDirection(int value)
    {
        var result = VoteDirection.Create(value);

        Assert.IsTrue(result.IsError);
        Assert.AreEqual(LanPartyErrors.InvalidVoteDirection, result.FirstError);
    }
}
