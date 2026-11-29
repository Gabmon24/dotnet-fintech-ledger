using FintechLedger.Domain.Exceptions;
using FintechLedger.Domain.ValueObjects;
using Xunit;

namespace FintechLedger.UnitTests.Domain;

public class MoneyTests
{
    [Fact]
    public void Money_ShouldCreateInstance_WhenValidAmountAndCurrency()
    {
        var money = new Money(1500.50m, "USD");

        Assert.Equal(1500.50m, money.Amount);
        Assert.Equal("USD", money.Currency);
    }

    [Fact]
    public void Money_ShouldThrowException_WhenAmountIsNegative()
    {
        Assert.Throws<InvalidAmountException>(() => new Money(-100m, "USD"));
    }

    [Fact]
    public void Money_ShouldThrowException_WhenCurrencyIsEmpty()
    {
        Assert.Throws<ArgumentException>(() => new Money(100m, ""));
    }

    [Fact]
    public void Add_ShouldSumAmounts_WhenCurrenciesMatch()
    {
        var m1 = new Money(100m, "USD");
        var m2 = new Money(50m, "USD");

        var result = m1 + m2;

        Assert.Equal(150m, result.Amount);
        Assert.Equal("USD", result.Currency);
    }

    [Fact]
    public void Add_ShouldThrowCurrencyMismatchException_WhenCurrenciesDiffer()
    {
        var m1 = new Money(100m, "USD");
        var m2 = new Money(50m, "COP");

        Assert.Throws<CurrencyMismatchException>(() => m1 + m2);
    }

    [Fact]
    public void Subtract_ShouldThrowInvalidAmountException_WhenResultWouldBeNegative()
    {
        var m1 = new Money(50m, "USD");
        var m2 = new Money(100m, "USD");

        Assert.Throws<InvalidAmountException>(() => m1 - m2);
    }

    [Fact]
    public void ComparisonOperators_ShouldWorkAccurately()
    {
        var m1 = new Money(200m, "USD");
        var m2 = new Money(100m, "USD");

        Assert.True(m1 > m2);
        Assert.True(m2 < m1);
        Assert.True(m1 >= m2);
        Assert.False(m1 == m2);
    }
}
