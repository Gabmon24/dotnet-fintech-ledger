using FintechLedger.Application.Transactions.Commands;
using FintechLedger.Application.Transactions.DTOs;
using FintechLedger.Domain.Entities;
using FintechLedger.Domain.Exceptions;
using FintechLedger.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace FintechLedger.UnitTests.Application;

public class TransactionServiceTests
{
    private ApplicationDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task TransferAsync_ShouldExecuteAtomicDoubleEntry_WhenFundsAreSufficient()
    {
        var context = CreateInMemoryDbContext();
        var service = new TransactionService(context);

        var source = new Account("SRC-01", "Empresa A", "USD", 1000m);
        var target = new Account("TGT-02", "Proveedor B", "USD", 200m);
        await context.AddAccountAsync(source);
        await context.AddAccountAsync(target);
        await context.SaveChangesAsync();

        var request = new TransferRequest(
            IdempotencyKey: "tx-uuid-12345",
            SourceAccountId: source.Id,
            TargetAccountId: target.Id,
            Amount: 300m,
            Currency: "USD",
            Description: "Pago de servicios profesionales"
        );

        var result = await service.TransferAsync(request);

        Assert.Equal("Completed", result.Status);
        Assert.Equal(300m, result.Amount);

        // Verify updated account balances
        var updatedSource = await service.GetAccountAsync(source.Id);
        var updatedTarget = await service.GetAccountAsync(target.Id);

        Assert.Equal(700m, updatedSource!.Balance);
        Assert.Equal(500m, updatedTarget!.Balance);

        // Verify balanced double-entry ledger
        var entries = context.LedgerEntries.Where(e => e.TransactionId == result.Id).ToList();
        Assert.Equal(2, entries.Count);
        Assert.Contains(entries, e => e.AccountId == source.Id && e.Type == Domain.Enums.EntryType.Debit && e.Amount == 300m);
        Assert.Contains(entries, e => e.AccountId == target.Id && e.Type == Domain.Enums.EntryType.Credit && e.Amount == 300m);
    }

    [Fact]
    public async Task TransferAsync_ShouldBeIdempotent_WhenSameIdempotencyKeyReplayed()
    {
        var context = CreateInMemoryDbContext();
        var service = new TransactionService(context);

        var source = new Account("SRC-01", "Empresa A", "USD", 1000m);
        var target = new Account("TGT-02", "Proveedor B", "USD", 200m);
        await context.AddAccountAsync(source);
        await context.AddAccountAsync(target);
        await context.SaveChangesAsync();

        var request = new TransferRequest(
            IdempotencyKey: "unique-key-999",
            SourceAccountId: source.Id,
            TargetAccountId: target.Id,
            Amount: 250m,
            Currency: "USD",
            Description: "Intento repetido de red"
        );

        // First transfer
        var firstResult = await service.TransferAsync(request);
        // Replayed transfer with exact same idempotency key
        var secondResult = await service.TransferAsync(request);

        Assert.Equal(firstResult.Id, secondResult.Id);

        // Balance must only have been debited ONCE!
        var updatedSource = await service.GetAccountAsync(source.Id);
        Assert.Equal(750m, updatedSource!.Balance);
    }

    [Fact]
    public async Task TransferAsync_ShouldThrowInsufficientFundsException_AndNotAlterBalances()
    {
        var context = CreateInMemoryDbContext();
        var service = new TransactionService(context);

        var source = new Account("SRC-01", "Empresa A", "USD", 100m);
        var target = new Account("TGT-02", "Proveedor B", "USD", 50m);
        await context.AddAccountAsync(source);
        await context.AddAccountAsync(target);
        await context.SaveChangesAsync();

        var request = new TransferRequest(
            IdempotencyKey: "fail-key-001",
            SourceAccountId: source.Id,
            TargetAccountId: target.Id,
            Amount: 500m,
            Currency: "USD",
            Description: "Sobregiro no permitido"
        );

        await Assert.ThrowsAsync<InsufficientFundsException>(() => service.TransferAsync(request));

        // Balances must remain unchanged
        var updatedSource = await service.GetAccountAsync(source.Id);
        var updatedTarget = await service.GetAccountAsync(target.Id);

        Assert.Equal(100m, updatedSource!.Balance);
        Assert.Equal(50m, updatedTarget!.Balance);
    }
}
