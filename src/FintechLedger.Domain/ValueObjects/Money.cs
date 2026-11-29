using FintechLedger.Domain.Exceptions;

namespace FintechLedger.Domain.ValueObjects;

/// <summary>
/// Immutable value object representing financial monetary amounts.
/// Enforces precision, currency consistency, and arithmetic invariants.
/// </summary>
public record Money
{
    public decimal Amount { get; }
    public string Currency { get; }

    public Money(decimal amount, string currency)
    {
        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency code cannot be null or whitespace.", nameof(currency));

        if (amount < 0)
            throw new InvalidAmountException($"Monetary amount cannot be negative: {amount}.");

        Amount = decimal.Round(amount, 4, MidpointRounding.AwayFromZero);
        Currency = currency.Trim().ToUpperInvariant();
    }

    public static Money Zero(string currency) => new(0m, currency);

    public static Money From(decimal amount, string currency) => new(amount, currency);

    public Money Add(Money other)
    {
        AssertSameCurrency(other);
        return new Money(Amount + other.Amount, Currency);
    }

    public Money Subtract(Money other)
    {
        AssertSameCurrency(other);
        if (Amount < other.Amount)
            throw new InvalidAmountException($"Cannot subtract {other.Amount} from {Amount}. Resulting amount cannot be negative.");

        return new Money(Amount - other.Amount, Currency);
    }

    private void AssertSameCurrency(Money other)
    {
        if (!string.Equals(Currency, other.Currency, StringComparison.OrdinalIgnoreCase))
            throw new CurrencyMismatchException(Currency, other.Currency);
    }

    public static Money operator +(Money left, Money right) => left.Add(right);
    public static Money operator -(Money left, Money right) => left.Subtract(right);

    public static bool operator >(Money left, Money right)
    {
        left.AssertSameCurrency(right);
        return left.Amount > right.Amount;
    }

    public static bool operator <(Money left, Money right)
    {
        left.AssertSameCurrency(right);
        return left.Amount < right.Amount;
    }

    public static bool operator >=(Money left, Money right)
    {
        left.AssertSameCurrency(right);
        return left.Amount >= right.Amount;
    }

    public static bool operator <=(Money left, Money right)
    {
        left.AssertSameCurrency(right);
        return left.Amount <= right.Amount;
    }

    public override string ToString() => $"{Amount:N2} {Currency}";
}
