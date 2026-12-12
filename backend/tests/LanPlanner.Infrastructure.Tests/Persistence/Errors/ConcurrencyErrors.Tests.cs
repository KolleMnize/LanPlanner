using LanPlanner.Domain.Games;
using LanPlanner.Infrastructure.Persistence.Errors;

namespace LanPlanner.Infrastructure.Tests.Persistence.Errors;

[TestClass]
public class ConcurrencyErrorsTests
{
    [TestMethod]
    public void Translate_Game_ReturnsGameConcurrentlyModified()
    {
        // act
        var result = ConcurrencyErrors.Translate(typeof(Game));

        // assert
        Assert.IsNotNull(result);
        Assert.AreEqual(GameErrors.ConcurrentlyModified, result);
    }

    [TestMethod]
    public void Translate_GameMode_ReturnsGameConcurrentlyModified()
    {
        // act
        var result = ConcurrencyErrors.Translate(typeof(GameMode));

        // assert
        Assert.IsNotNull(result);
        Assert.AreEqual(GameErrors.ConcurrentlyModified, result);
    }

    [TestMethod]
    public void Translate_UnknownType_ReturnsNull()
    {
        // act
        var result = ConcurrencyErrors.Translate(typeof(object));

        // assert
        Assert.IsNull(result);
    }

    [TestMethod]
    public void Translate_Rating_ReturnsConcurrentlyModified()
    {
        // act
        var result = ConcurrencyErrors.Translate(typeof(Rating));

        // assert
        Assert.IsNotNull(result);
        Assert.AreEqual(GameErrors.ConcurrentlyModified, result);
    }

    [TestMethod]
    public void Translate_GameOwner_ReturnsConcurrentlyModified()
    {
        // act
        var result = ConcurrencyErrors.Translate(typeof(GameOwner));

        // assert
        Assert.IsNotNull(result);
        Assert.AreEqual(GameErrors.ConcurrentlyModified, result);
    }
}
