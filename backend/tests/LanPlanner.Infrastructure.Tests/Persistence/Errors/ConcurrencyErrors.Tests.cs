using LanPlanner.Domain.Games;
using LanPlanner.Infrastructure.Persistence.Errors;

namespace LanPlanner.Infrastructure.Tests.Persistence.Errors;

[TestClass]
public class ConcurrencyErrorsTests
{
    [TestMethod]
    public void Translate_ReturnsError_ForGameEntity()
    {
        // act
        var result = ConcurrencyErrors.Translate(typeof(Game));

        // assert
        Assert.IsNotNull(result);
        Assert.AreEqual(GameErrors.ConcurrentlyModified, result);
    }
}
