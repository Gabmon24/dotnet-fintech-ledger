using FintechLedger.Domain.Enums;
using FintechLedger.Domain.ValueObjects;

namespace FintechLedger.Domain.Entities;

/// <summary>
/// Financial Transaction entity representing money movement.
/// Contains an IdempotencyKey to prevent duplicate charges or double spending.
/// </summary>
public class Transaction
{
    public Guid Id { get; private set; }
    public string IdempotencyKey { get; private set; } = string.Empty;
    public Guid? SourceAccountId { get; private set; }
    public Guid? TargetAccountId { get; private set; }
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = "USD";
    public TransactionType Type { get; private set; }
    public TransactionStatus Status { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public string? FailureReason { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? CompletedAtUtc { get; private set; }

    private readonly List<LedgerEntry> _ledgerEntries = new();
    public IReadOnlyCollection<LedgerEntry> LedgerEntries => _ledgerEntries.AsReadOnly();

    private Transaction() { }

    public Transaction(
        string idempotencyKey,
        Guid? sourceAccountId,
        Guid? targetAccountId,
        Money money,
        TransactionType type,
        string description)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
            throw new ArgumentException("Idempotency key is required.", nameof(idempotencyKey));

        if (sourceAccountId == null && targetAccountId == null)
            throw new ArgumentException("Transaction must have at least one participant account.");

        Id = Guid.NewGuid();
        IdempotencyKey = idempotencyKey.Trim();
        SourceAccountId = sourceAccountId;
        TargetAccountId = targetAccountId;
        Amount = money.Amount;
        Currency = money.Currency;
        Type = type;
        Status = TransactionStatus.Pending;
        Description = description.Trim();
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void MarkCompleted()
    {
        Status = TransactionStatus.Completed;
        CompletedAtUtc = DateTime.UtcNow;
    }

    public void MarkFailed(string reason)
    {
        Status = TransactionStatus.Failed;
        FailureReason = reason;
        CompletedAtUtc = DateTime.UtcNow;
    }

    public void AddLedgerEntry(Guid accountId, decimal amount, EntryType entryType)
    {
        _ledgerEntries.Add(new LedgerEntry(Id, accountId, amount, Currency, entryType));
    }
}

/// <summary>
/// Double-entry bookkeeping ledger record.
/// Every transaction creates balanced Debit and Credit legs.
/// </summary>
public class LedgerEntry
{
    public Guid Id { get; private set; }
    public Guid TransactionId { get; private set; }
    public Guid AccountId { get; private set; }
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = "USD";
    public EntryType Type { get; private set; }
    public DateTime TimestampUtc { get; private set; }

    private LedgerEntry() { }

    public LedgerEntry(Guid transactionId, Guid accountId, decimal amount, string currency, EntryType type)
    {
        Id = Guid.NewGuid();
        TransactionId = transactionId;
        AccountId = accountId;
        Amount = amount;
        Currency = currency;
        Type = type;
        TimestampUtc = DateTime.UtcNow;
    }
}
