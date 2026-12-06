using LanPlanner.Domain.Games;

namespace LanPlanner.Domain.Tests.GamesTests;

public partial class GameIdValueObjectTests
{
    [TestMethod]
    public void New_ReturnsGameId()
    {
        //Act
        var result = GameId.New();

        //Assert
        Assert.IsTrue(result.IsSuccess);
        Assert.IsInstanceOfType(result.Value.Value, typeof(Guid));
    }
}
