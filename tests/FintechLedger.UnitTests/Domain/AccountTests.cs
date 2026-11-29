using FintechLedger.Domain.Entities;
using FintechLedger.Domain.Enums;
using FintechLedger.Domain.Exceptions;
using FintechLedger.Domain.ValueObjects;
using Xunit;

namespace FintechLedger.UnitTests.Domain;

public class AccountTests
{
    [Fact]
    public void Account_ShouldInitializeWithCorrectBalance_WhenCreated()
    {
        var account = new Account("ACC-1001", "Gabriel Montiel", "USD", 500m);

        Assert.Equal("ACC-1001", account.AccountNumber);
        Assert.Equal("Gabriel Montiel", account.AccountHolderName);
        Assert.Equal(500m, account.BalanceAmount);
        Assert.Equal("USD", account.Currency);
        Assert.Equal(AccountStatus.Active, account.Status);
    }

    [Fact]
    public void Credit_ShouldIncreaseBalance_WhenValidMoneyProvided()
    {
        var account = new Account("ACC-1001", "Gabriel Montiel", "USD", 100m);
        var creditAmount = new Money(50m, "USD");

        account.Credit(creditAmount);

        Assert.Equal(150m, account.BalanceAmount);
    }

    [Fact]
    public void Debit_ShouldDecreaseBalance_WhenSufficientFunds()
    {
        var account = new Account("ACC-1001", "Gabriel Montiel", "USD", 200m);
        var debitAmount = new Money(75m, "USD");

        account.Debit(debitAmount);

        Assert.Equal(125m, account.BalanceAmount);
    }

    [Fact]
    public void Debit_ShouldThrowInsufficientFundsException_WhenOverdraftAttempted()
    {
        var account = new Account("ACC-1001", "Gabriel Montiel", "USD", 100m);
        var debitAmount = new Money(150m, "USD");

        Assert.Throws<InsufficientFundsException>(() => account.Debit(debitAmount));
    }

    [Fact]
    public void Debit_ShouldThrowInactiveAccountException_WhenAccountIsFrozen()
    {
        var account = new Account("ACC-1001", "Gabriel Montiel", "USD", 500m);
        account.Freeze();

        var debitAmount = new Money(50m, "USD");

        Assert.Throws<InactiveAccountException>(() => account.Debit(debitAmount));
    }
}
