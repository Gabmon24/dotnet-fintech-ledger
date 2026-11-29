namespace FintechLedger.Domain.Exceptions;

public abstract class DomainException : Exception
{
    protected DomainException(string message) : base(message) { }
}

public class InsufficientFundsException : DomainException
{
    public InsufficientFundsException(Guid accountId, decimal attempted, decimal currentBalance, string currency)
        : base($"Account '{accountId}' has insufficient funds. Attempted to withdraw {attempted} {currency}, but available balance is {currentBalance} {currency}.") { }
}

public class CurrencyMismatchException : DomainException
{
    public CurrencyMismatchException(string expected, string actual)
        : base($"Currency mismatch: Expected '{expected}', but received '{actual}'.") { }
}

public class InvalidAmountException : DomainException
{
    public InvalidAmountException(string message) : base(message) { }
}

public class InactiveAccountException : DomainException
{
    public InactiveAccountException(Guid accountId, string status)
        : base($"Account '{accountId}' is not active. Current status: '{status}'. Operation rejected.") { }
}
