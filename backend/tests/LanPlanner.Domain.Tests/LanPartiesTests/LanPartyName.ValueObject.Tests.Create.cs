using LanPlanner.Domain.LanParties;

namespace LanPlanner.Domain.Tests.LanPartiesTests;

[TestClass]
public partial class LanPartyNameValueObjectTests
{
    [TestMethod]
    public void Create_NameWithWhitespace_ReturnsTrimmedName()
    {
        var name = "      Valid Name   ";
        var trimmed = name.Trim();

        var result = LanPartyName.Create(name);

        Assert.IsFalse(result.IsError);
        Assert.AreEqual(trimmed, result.Value.Value);
    }

    [TestMethod]
    public void Create_NameWithMaxLength_ReturnsName()
    {
        var name = new string('a', LanPartyName.MaxLength);
        var trimmed = name.Trim();

        var result = LanPartyName.Create(name);

        Assert.IsFalse(result.IsError);
        Assert.AreEqual(trimmed, result.Value.Value);
    }

    [TestMethod]
    public void Create_WhitespaceName_ReturnsNameRequired()
    {
        var name = "   ";

        var result = LanPartyName.Create(name);

        Assert.IsTrue(result.IsError);
        Assert.AreEqual(LanPartyErrors.NameRequired, result.FirstError);
    }

    [TestMethod]
    public void Create_EmptyName_ReturnsNameRequired()
    {
        var result = LanPartyName.Create(string.Empty);

        Assert.IsTrue(result.IsError);
        Assert.AreEqual(LanPartyErrors.NameRequired, result.FirstError);
    }

    [TestMethod]
    public void Create_NameTooLong_ReturnsNameTooLong()
    {
        var name = new string('a', LanPartyName.MaxLength + 1);

        var result = LanPartyName.Create(name);

        Assert.IsTrue(result.IsError);
        Assert.AreEqual(LanPartyErrors.NameTooLong, result.FirstError);
    }

    [TestMethod]
    public void Create_ValidName_ReturnsName()
    {
        var name = "Valid Name";

        var result = LanPartyName.Create(name);

        Assert.IsFalse(result.IsError);
        Assert.AreEqual(name, result.Value.Value);
    }
}