using FintechLedger.Application.Common.Interfaces;
using FintechLedger.Application.Transactions.DTOs;
using FintechLedger.Domain.Entities;
using FintechLedger.Domain.Enums;
using FintechLedger.Domain.Exceptions;
using FintechLedger.Domain.ValueObjects;

namespace FintechLedger.Application.Transactions.Commands;

public interface ITransactionService
{
    Task<AccountDto> CreateAccountAsync(CreateAccountRequest request, CancellationToken ct = default);
    Task<TransactionDto> DepositAsync(DepositRequest request, CancellationToken ct = default);
    Task<TransactionDto> TransferAsync(TransferRequest request, CancellationToken ct = default);
    Task<AccountDto?> GetAccountAsync(Guid accountId, CancellationToken ct = default);
    Task<IEnumerable<TransactionDto>> GetAccountTransactionsAsync(Guid accountId, CancellationToken ct = default);
}

public class TransactionService : ITransactionService
{
    private readonly IApplicationDbContext _context;

    public TransactionService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<AccountDto> CreateAccountAsync(CreateAccountRequest request, CancellationToken ct = default)
    {
        var existing = await _context.GetAccountByNumberAsync(request.AccountNumber, ct);
        if (existing != null)
            throw new InvalidOperationException($"An account with number '{request.AccountNumber}' already exists.");

        var account = new Account(request.AccountNumber, request.AccountHolderName, request.Currency, request.InitialBalance);
        await _context.AddAccountAsync(account, ct);
        await _context.SaveChangesAsync(ct);

        return MapAccountToDto(account);
    }

    public async Task<TransactionDto> DepositAsync(DepositRequest request, CancellationToken ct = default)
    {
        // 1. Idempotency Check
        var existingTx = await _context.GetTransactionByIdempotencyKeyAsync(request.IdempotencyKey, ct);
        if (existingTx != null)
            return MapTransactionToDto(existingTx);

        // 2. Fetch Account
        var account = await _context.GetAccountByIdAsync(request.AccountId, ct)
            ?? throw new KeyNotFoundException($"Account '{request.AccountId}' not found.");

        var money = new Money(request.Amount, request.Currency);
        var transaction = new Transaction(
            request.IdempotencyKey,
            null,
            account.Id,
            money,
            TransactionType.Deposit,
            request.Description
        );

        try
        {
            account.Credit(money);
            transaction.AddLedgerEntry(account.Id, money.Amount, EntryType.Credit);
            transaction.MarkCompleted();
        }
        catch (Exception ex)
        {
            transaction.MarkFailed(ex.Message);
            await _context.AddTransactionAsync(transaction, ct);
            await _context.SaveChangesAsync(ct);
            throw;
        }

        await _context.AddTransactionAsync(transaction, ct);
        await _context.SaveChangesAsync(ct);

        return MapTransactionToDto(transaction);
    }

    public async Task<TransactionDto> TransferAsync(TransferRequest request, CancellationToken ct = default)
    {
        // 1. Idempotency Check
        var existingTx = await _context.GetTransactionByIdempotencyKeyAsync(request.IdempotencyKey, ct);
        if (existingTx != null)
            return MapTransactionToDto(existingTx);

        if (request.SourceAccountId == request.TargetAccountId)
            throw new InvalidOperationException("Source and target accounts cannot be identical.");

        // 2. Fetch Both Accounts
        var sourceAccount = await _context.GetAccountByIdAsync(request.SourceAccountId, ct)
            ?? throw new KeyNotFoundException($"Source account '{request.SourceAccountId}' not found.");

        var targetAccount = await _context.GetAccountByIdAsync(request.TargetAccountId, ct)
            ?? throw new KeyNotFoundException($"Target account '{request.TargetAccountId}' not found.");

        var money = new Money(request.Amount, request.Currency);
        var transaction = new Transaction(
            request.IdempotencyKey,
            sourceAccount.Id,
            targetAccount.Id,
            money,
            TransactionType.Transfer,
            request.Description
        );

        try
        {
            // Double-entry atomic execution
            sourceAccount.Debit(money);
            targetAccount.Credit(money);

            // Balanced ledger legs: Debit source, Credit target
            transaction.AddLedgerEntry(sourceAccount.Id, money.Amount, EntryType.Debit);
            transaction.AddLedgerEntry(targetAccount.Id, money.Amount, EntryType.Credit);
            transaction.MarkCompleted();
        }
        catch (Exception ex)
        {
            transaction.MarkFailed(ex.Message);
            await _context.AddTransactionAsync(transaction, ct);
            await _context.SaveChangesAsync(ct);
            throw;
        }

        await _context.AddTransactionAsync(transaction, ct);
        await _context.SaveChangesAsync(ct);

        return MapTransactionToDto(transaction);
    }

    public async Task<AccountDto?> GetAccountAsync(Guid accountId, CancellationToken ct = default)
    {
        var account = await _context.GetAccountByIdAsync(accountId, ct);
        return account == null ? null : MapAccountToDto(account);
    }

    public async Task<IEnumerable<TransactionDto>> GetAccountTransactionsAsync(Guid accountId, CancellationToken ct = default)
    {
        var txs = _context.Transactions
            .Where(t => t.SourceAccountId == accountId || t.TargetAccountId == accountId)
            .OrderByDescending(t => t.CreatedAtUtc)
            .Take(50)
            .ToList();

        return txs.Select(MapTransactionToDto);
    }

    private static AccountDto MapAccountToDto(Account a) =>
        new(a.Id, a.AccountNumber, a.AccountHolderName, a.BalanceAmount, a.Currency, a.Status.ToString(), a.CreatedAtUtc);

    private static TransactionDto MapTransactionToDto(Transaction t) =>
        new(t.Id, t.IdempotencyKey, t.SourceAccountId, t.TargetAccountId, t.Amount, t.Currency, t.Type.ToString(), t.Status.ToString(), t.Description, t.CreatedAtUtc, t.CompletedAtUtc);
}
