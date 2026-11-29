using FintechLedger.Application.Common.Interfaces;
using FintechLedger.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FintechLedger.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<LedgerEntry> LedgerEntries => Set<LedgerEntry>();

    IQueryable<Account> IApplicationDbContext.Accounts => Accounts.AsNoTracking();
    IQueryable<Transaction> IApplicationDbContext.Transactions => Transactions.AsNoTracking();
    IQueryable<LedgerEntry> IApplicationDbContext.LedgerEntries => LedgerEntries.AsNoTracking();

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Account Entity Configuration
        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.AccountNumber).IsUnique();
            entity.Property(e => e.AccountNumber).HasMaxLength(32).IsRequired();
            entity.Property(e => e.AccountHolderName).HasMaxLength(128).IsRequired();
            entity.Property(e => e.Currency).HasMaxLength(3).IsRequired();
            entity.Property(e => e.BalanceAmount).HasPrecision(18, 4);
        });

        // Transaction Entity Configuration
        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.IdempotencyKey).IsUnique();
            entity.Property(e => e.IdempotencyKey).HasMaxLength(128).IsRequired();
            entity.Property(e => e.Amount).HasPrecision(18, 4);
            entity.Property(e => e.Currency).HasMaxLength(3).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(256);
            entity.HasMany(e => e.LedgerEntries).WithOne().HasForeignKey(e => e.TransactionId);
        });

        // LedgerEntry Entity Configuration
        modelBuilder.Entity<LedgerEntry>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.AccountId, e.TimestampUtc });
            entity.Property(e => e.Amount).HasPrecision(18, 4);
            entity.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        });
    }

    public async Task<Account?> GetAccountByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await Accounts.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<Account?> GetAccountByNumberAsync(string accountNumber, CancellationToken cancellationToken = default)
    {
        return await Accounts.FirstOrDefaultAsync(a => a.AccountNumber == accountNumber, cancellationToken);
    }

    public async Task<Transaction?> GetTransactionByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default)
    {
        return await Transactions
            .Include(t => t.LedgerEntries)
            .FirstOrDefaultAsync(t => t.IdempotencyKey == idempotencyKey, cancellationToken);
    }

    public async Task AddAccountAsync(Account account, CancellationToken cancellationToken = default)
    {
        await Accounts.AddAsync(account, cancellationToken);
    }

    public async Task AddTransactionAsync(Transaction transaction, CancellationToken cancellationToken = default)
    {
        await Transactions.AddAsync(transaction, cancellationToken);
    }

    public async Task AddLedgerEntryAsync(LedgerEntry entry, CancellationToken cancellationToken = default)
    {
        await LedgerEntries.AddAsync(entry, cancellationToken);
    }
}
