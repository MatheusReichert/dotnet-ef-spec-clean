using MyApp.Domain.Exceptions;
using MyApp.Domain.ValueObjects;

namespace MyApp.Tests.Domain;

public class MoneyTests
{
    [Fact]
    public void Of_ValidAmount_CreatesInstance()
    {
        var money = Money.Of(100m, "BRL");

        Assert.Equal(100m, money.Amount);
        Assert.Equal("BRL", money.Currency);
    }

    [Fact]
    public void Of_NegativeAmount_Throws()
    {
        Assert.Throws<DomainException>(() => Money.Of(-1m));
    }

    [Fact]
    public void Of_EmptyCurrency_Throws()
    {
        Assert.Throws<DomainException>(() => Money.Of(10m, ""));
    }

    [Fact]
    public void Of_NormalizesToUpperCase()
    {
        var money = Money.Of(50m, "usd");

        Assert.Equal("USD", money.Currency);
    }

    [Fact]
    public void Of_RoundsToTwoDecimals()
    {
        var money = Money.Of(10.999m);

        Assert.Equal(11.00m, money.Amount);
    }

    [Fact]
    public void Add_SameCurrency_Sums()
    {
        var a = Money.Of(30m);
        var b = Money.Of(20m);

        var result = a.Add(b);

        Assert.Equal(50m, result.Amount);
    }

    [Fact]
    public void Add_DifferentCurrencies_Throws()
    {
        var brl = Money.Of(30m, "BRL");
        var usd = Money.Of(20m, "USD");

        Assert.Throws<DomainException>(() => brl.Add(usd));
    }

    [Fact]
    public void Subtract_SameCurrency_Subtracts()
    {
        var a = Money.Of(50m);
        var b = Money.Of(20m);

        var result = a.Subtract(b);

        Assert.Equal(30m, result.Amount);
    }

    [Fact]
    public void Subtract_ResultNegative_Throws()
    {
        var a = Money.Of(10m);
        var b = Money.Of(20m);

        Assert.Throws<DomainException>(() => a.Subtract(b));
    }

    [Fact]
    public void ApplyDiscount_ValidPercentual_ReducesAmount()
    {
        var money = Money.Of(100m);

        var result = money.ApplyDiscount(10m);

        Assert.Equal(90m, result.Amount);
    }

    [Fact]
    public void ApplyDiscount_Zero_ReturnsSameAmount()
    {
        var money = Money.Of(100m);

        var result = money.ApplyDiscount(0m);

        Assert.Equal(100m, result.Amount);
    }

    [Fact]
    public void ApplyDiscount_Hundred_ReturnsZero()
    {
        var money = Money.Of(100m);

        var result = money.ApplyDiscount(100m);

        Assert.Equal(0m, result.Amount);
    }

    [Fact]
    public void ApplyDiscount_OverHundred_Throws()
    {
        var money = Money.Of(100m);

        Assert.Throws<DomainException>(() => money.ApplyDiscount(101m));
    }

    [Fact]
    public void Equals_SameAmountAndCurrency_True()
    {
        var a = Money.Of(50m, "BRL");
        var b = Money.Of(50m, "BRL");

        Assert.Equal(a, b);
    }

    [Fact]
    public void Equals_DifferentAmount_False()
    {
        var a = Money.Of(50m);
        var b = Money.Of(60m);

        Assert.NotEqual(a, b);
    }
}
