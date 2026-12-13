using LanPlanner.Domain.LanParties;

namespace LanPlanner.Domain.Tests.LanPartiesTests;

public partial class LanPartyIdValueObjectTests
{
    [TestMethod]
    public void New_ReturnsLanPartyId()
    {
        //Act
        var result = LanPartyId.New();

        //Assert
        Assert.IsNotNull(result);
        Assert.IsInstanceOfType(result, typeof(LanPartyId));
        Assert.IsInstanceOfType(result.Value, typeof(Guid));
    }
}
