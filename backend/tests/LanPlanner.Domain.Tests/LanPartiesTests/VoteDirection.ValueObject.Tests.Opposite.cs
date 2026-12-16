using LanPlanner.Domain.LanParties;

namespace LanPlanner.Domain.Tests.LanPartiesTests;

public partial class VoteDirectionValueObjectTests
{
    [TestMethod]
    public void Opposite_Up_ReturnsDown()
    {
        var result = VoteDirection.Up.Opposite();

        Assert.AreEqual(VoteDirection.Down, result);
    }

    [TestMethod]
    public void Opposite_Down_ReturnsUp()
    {
        var result = VoteDirection.Down.Opposite();

        Assert.AreEqual(VoteDirection.Up, result);
    }
}
