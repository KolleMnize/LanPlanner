using LanPlanner.Domain.LanParties;

namespace LanPlanner.Domain.Tests.LanPartiesTests;

public partial class LanPartyIdValueObjectTests
{
    [TestMethod]
    public void New_Called_ReturnsNonEmptyId()
    {
        //Act
        var result = LanPartyId.New();

        //Assert
        Assert.IsNotNull(result);
        Assert.IsInstanceOfType(result, typeof(LanPartyId));
        Assert.AreNotEqual(Guid.Empty, result.Value);
    }
}
