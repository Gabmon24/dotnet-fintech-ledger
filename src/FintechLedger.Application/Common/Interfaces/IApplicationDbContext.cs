using FintechLedger.Domain.Entities;

namespace FintechLedger.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    IQueryable<Account> Accounts { get; }
    IQueryable<Transaction> Transactions { get; }
    IQueryable<LedgerEntry> LedgerEntries { get; }

    Task<Account?> GetAccountByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Account?> GetAccountByNumberAsync(string accountNumber, CancellationToken cancellationToken = default);
    Task<Transaction?> GetTransactionByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default);

    Task AddAccountAsync(Account account, CancellationToken cancellationToken = default);
    Task AddTransactionAsync(Transaction transaction, CancellationToken cancellationToken = default);
    Task AddLedgerEntryAsync(LedgerEntry entry, CancellationToken cancellationToken = default);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
