using FintechLedger.Domain.Enums;
using FintechLedger.Domain.Exceptions;
using FintechLedger.Domain.ValueObjects;

namespace FintechLedger.Domain.Entities;

/// <summary>
/// Account Aggregate Root.
/// Enforces business invariants: overdraft protection, active status, and audit timestamps.
/// </summary>
public class Account
{
    public Guid Id { get; private set; }
    public string AccountNumber { get; private set; } = string.Empty;
    public string AccountHolderName { get; private set; } = string.Empty;
    public string Currency { get; private set; } = "USD";
    public decimal BalanceAmount { get; private set; }
    public AccountStatus Status { get; private set; } = AccountStatus.Active;
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }

    // EF Core constructor
    private Account() { }

    public Account(string accountNumber, string accountHolderName, string currency, decimal initialBalance = 0m)
    {
        if (string.IsNullOrWhiteSpace(accountNumber))
            throw new ArgumentException("Account number cannot be empty.", nameof(accountNumber));

        if (string.IsNullOrWhiteSpace(accountHolderName))
            throw new ArgumentException("Account holder name cannot be empty.", nameof(accountHolderName));

        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency code cannot be empty.", nameof(currency));

        Id = Guid.NewGuid();
        AccountNumber = accountNumber.Trim().ToUpperInvariant();
        AccountHolderName = accountHolderName.Trim();
        Currency = currency.Trim().ToUpperInvariant();
        BalanceAmount = initialBalance >= 0 ? initialBalance : throw new InvalidAmountException("Initial balance cannot be negative.");
        Status = AccountStatus.Active;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Money GetBalance() => new(BalanceAmount, Currency);

    public void Credit(Money amount)
    {
        AssertActive();
        if (amount.Currency != Currency)
            throw new CurrencyMismatchException(Currency, amount.Currency);

        BalanceAmount += amount.Amount;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Debit(Money amount)
    {
        AssertActive();
        if (amount.Currency != Currency)
            throw new CurrencyMismatchException(Currency, amount.Currency);

        if (BalanceAmount < amount.Amount)
            throw new InsufficientFundsException(Id, amount.Amount, BalanceAmount, Currency);

        BalanceAmount -= amount.Amount;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Freeze()
    {
        Status = AccountStatus.Frozen;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Unfreeze()
    {
        Status = AccountStatus.Active;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Close()
    {
        if (BalanceAmount > 0)
            throw new InvalidOperationException($"Cannot close account with remaining balance of {BalanceAmount} {Currency}. Withdraw funds first.");

        Status = AccountStatus.Closed;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    private void AssertActive()
    {
        if (Status != AccountStatus.Active)
            throw new InactiveAccountException(Id, Status.ToString());
    }
}
