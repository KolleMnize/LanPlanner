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
        Assert.IsNotNull(result);
        Assert.IsInstanceOfType(result.Value, typeof(Guid));
    }
}
