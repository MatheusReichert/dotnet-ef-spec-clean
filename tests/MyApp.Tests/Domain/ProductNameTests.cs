using MyApp.Domain.Exceptions;
using MyApp.Domain.ValueObjects;

namespace MyApp.Tests.Domain;

public class ProductNameTests
{
    [Fact]
    public void Of_ValidName_CreatesInstance()
    {
        var name = ProductName.Of("Notebook");

        Assert.Equal("Notebook", name.Value);
    }

    [Fact]
    public void Of_TrimsWhitespace()
    {
        var name = ProductName.Of("  Notebook  ");

        Assert.Equal("Notebook", name.Value);
    }

    [Fact]
    public void Of_EmptyString_Throws()
    {
        Assert.Throws<DomainException>(() => ProductName.Of(""));
    }

    [Fact]
    public void Of_WhitespaceOnly_Throws()
    {
        Assert.Throws<DomainException>(() => ProductName.Of("   "));
    }

    [Fact]
    public void Of_ExceeedsMaxLength_Throws()
    {
        var longName = new string('x', 201);

        Assert.Throws<DomainException>(() => ProductName.Of(longName));
    }

    [Fact]
    public void Of_ExactMaxLength_Succeeds()
    {
        var maxName = new string('x', 200);

        var name = ProductName.Of(maxName);

        Assert.Equal(maxName, name.Value);
    }

    [Fact]
    public void ToString_ReturnsValue()
    {
        var name = ProductName.Of("Keyboard");

        Assert.Equal("Keyboard", name.ToString());
    }
}
