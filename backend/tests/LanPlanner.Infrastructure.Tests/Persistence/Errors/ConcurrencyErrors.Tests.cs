using LanPlanner.Domain.Games;
using LanPlanner.Domain.LanParties;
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

    [TestMethod]
    public void Translate_LanParty_ReturnsConcurrentlyModified()
    {
        // act
        var result = ConcurrencyErrors.Translate(typeof(LanParty));

        // assert
        Assert.IsNotNull(result);
        Assert.AreEqual(LanPartyErrors.ConcurrentlyModified, result);
    }

    [TestMethod]
    public void Translate_Participant_ReturnsConcurrentlyModified()
    {
        // act
        var result = ConcurrencyErrors.Translate(typeof(Participant));

        // assert
        Assert.IsNotNull(result);
        Assert.AreEqual(LanPartyErrors.ConcurrentlyModified, result);
    }

    [TestMethod]
    public void Translate_Proposal_ReturnsConcurrentlyModified()
    {
        // act
        var result = ConcurrencyErrors.Translate(typeof(Proposal));

        // assert
        Assert.IsNotNull(result);
        Assert.AreEqual(LanPartyErrors.ConcurrentlyModified, result);
    }

    [TestMethod]
    public void Translate_Vote_ReturnsConcurrentlyModified()
    {
        // act
        var result = ConcurrencyErrors.Translate(typeof(Vote));

        // assert
        Assert.IsNotNull(result);
        Assert.AreEqual(LanPartyErrors.ConcurrentlyModified, result);
    }
    [TestMethod]
    public void Translate_Veto_ReturnsConcurrentlyModified()
    {
        // act
        var result = ConcurrencyErrors.Translate(typeof(Veto));

        // assert
        Assert.IsNotNull(result);
        Assert.AreEqual(LanPartyErrors.ConcurrentlyModified, result);
    }
}
