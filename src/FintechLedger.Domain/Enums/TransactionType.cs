namespace FintechLedger.Domain.Enums;

public enum TransactionType
{
    Deposit = 1,
    Withdrawal = 2,
    Transfer = 3,
    Fee = 4,
    Refund = 5
}

public enum TransactionStatus
{
    Pending = 1,
    Completed = 2,
    Failed = 3,
    Reversed = 4
}

public enum AccountStatus
{
    Active = 1,
    Suspended = 2,
    Closed = 3,
    Frozen = 4
}

public enum EntryType
{
    Debit = 1,
    Credit = 2
}
