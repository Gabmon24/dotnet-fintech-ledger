namespace FintechLedger.Application.Transactions.DTOs;

public record AccountDto(
    Guid Id,
    string AccountNumber,
    string AccountHolderName,
    decimal Balance,
    string Currency,
    string Status,
    DateTime CreatedAtUtc
);

public record TransactionDto(
    Guid Id,
    string IdempotencyKey,
    Guid? SourceAccountId,
    Guid? TargetAccountId,
    decimal Amount,
    string Currency,
    string Type,
    string Status,
    string Description,
    DateTime CreatedAtUtc,
    DateTime? CompletedAtUtc
);

public record CreateAccountRequest(
    string AccountNumber,
    string AccountHolderName,
    string Currency,
    decimal InitialBalance
);

public record DepositRequest(
    string IdempotencyKey,
    Guid AccountId,
    decimal Amount,
    string Currency,
    string Description
);

public record TransferRequest(
    string IdempotencyKey,
    Guid SourceAccountId,
    Guid TargetAccountId,
    decimal Amount,
    string Currency,
    string Description
);
