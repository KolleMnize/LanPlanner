using LanPlanner.Domain.LanParties;

namespace LanPlanner.Domain.Tests.LanPartiesTests;

[TestClass]
public partial class LanPartyNameValueObjectTests
{
    [TestMethod]
    public void Create_NameWithLeadingAndTrailingSpaces_ReturnsGameName()
    {
        var name = "      Valid Name   ";
        var trimmed = name.Trim();
        var normalized = trimmed.ToUpper();

        var result = LanPartyName.Create(name);

        Assert.IsFalse(result.IsError);
        Assert.AreEqual(trimmed, result.Value.Value);
        Assert.AreEqual(normalized, result.Value.Normalized);
    }

    [TestMethod]
    public void Create_NameWithMaxLength_ReturnsGameName()
    {
        var name = new string('a', LanPartyName.MaxLength);
        var trimmed = name.Trim();
        var normalized = trimmed.ToUpper();

        var result = LanPartyName.Create(name);

        Assert.IsFalse(result.IsError);
        Assert.AreEqual(trimmed, result.Value.Value);
        Assert.AreEqual(normalized, result.Value.Normalized);
    }

    [TestMethod]
    public void Create_EmptyName_ReturnsError()
    {
        var name = "   ";

        var result = LanPartyName.Create(name);

        Assert.IsTrue(result.IsError);
        Assert.AreEqual(LanPartyErrors.NameRequired, result.FirstError);
    }

    [TestMethod]
    public void Create_NameIsNull_ReturnsError()
    {
        var result = LanPartyName.Create(null!);

        Assert.IsTrue(result.IsError);
        Assert.AreEqual(LanPartyErrors.NameRequired, result.FirstError);
    }

    [TestMethod]
    public void Create_NameTooLong_ReturnsError()
    {
        var name = new string('a', LanPartyName.MaxLength + 1);

        var result = LanPartyName.Create(name);

        Assert.IsTrue(result.IsError);
        Assert.AreEqual(LanPartyErrors.NameTooLong, result.FirstError);
    }
}