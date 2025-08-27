using System.Data;
using Jahesh.SmartWallet.Domain.Common;
using Jahesh.SmartWallet.Domain.Contracts;
using Jahesh.SmartWallet.Domain.PolicyAggregate;
using Jahesh.SmartWallet.Domain.Services;
using Jahesh.SmartWallet.Domain.Transaction;
using Jahesh.SmartWallet.Domain.WalletAggregateRoot;
using Microsoft.EntityFrameworkCore.Storage;

namespace Jahesh.SmartWallet.Persistence;

public class SmartWalletDbContext : DbContext
{
    public DbSet<Wallet> Wallets { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Policy> Policies { get; set; }

    private IDbContextTransaction? _currentTransaction;
    public bool HasActiveTransaction => _currentTransaction != null;

    public SmartWalletDbContext(DbContextOptions<SmartWalletDbContext> options) : base(options)
    {
        base.Database.EnsureCreated();

        //Seed data
        if (Policies != null && !Policies.Any())
        {
            {
                List<PolicyItem> policyItems =
                [
                    PolicyItem.Create(PolicyType.Deposit, new GroupPermissionValidatorService.ObjectPermissionModel(true),1)
                        .Value,
                    PolicyItem.Create(PolicyType.Withdraw, new GroupPermissionValidatorService.ObjectPermissionModel(true))
                        .Value,
                    PolicyItem.Create(PolicyType.TransferIn,
                        new GroupPermissionValidatorService.ObjectPermissionModel(true)).Value,
                    PolicyItem.Create(PolicyType.TransferOut,
                        new GroupPermissionValidatorService.ObjectPermissionModel(true)).Value,
                    PolicyItem.Create(PolicyType.PurchaseOut,
                        new GroupPermissionValidatorService.ObjectPermissionModel(true)).Value
                ];
                Policies.Add(Policy.Create("Personal wallet", "قانون پایه کیف پول شخصی", policyItems).Value);
            }
            {
                List<PolicyItem> policyItems =
                [
                    PolicyItem.Create(PolicyType.PurchaseIn,
                        new GroupPermissionValidatorService.ObjectPermissionModel(true)).Value,
                    PolicyItem.Create(PolicyType.Settlement,
                        new GroupPermissionValidatorService.ObjectPermissionModel(true)).Value
                ];
                Policies.Add(Policy.Create("Business wallet", "قانون پایه کیف پول تجاری", policyItems).Value);
            }
            base.SaveChanges();
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SmartWalletDbContext).Assembly);
    }

    public async Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_currentTransaction != null) return null;

        _currentTransaction = await Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        return _currentTransaction;
    }

    public async Task CommitTransactionAsync(IDbContextTransaction transaction, CancellationToken cancellationToken = default)
    {
        if (transaction == null) throw new ArgumentNullException(nameof(transaction));
        if (transaction != _currentTransaction) throw new InvalidOperationException($"Transaction {transaction.TransactionId} is not current");

        try
        {
            await SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await RollbackTransactionAsync(cancellationToken);
            throw;
        }
        finally
        {
            if (HasActiveTransaction)
            {
                _currentTransaction.Dispose();
                _currentTransaction = null;
            }
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (_currentTransaction != null)
                await _currentTransaction.RollbackAsync(cancellationToken);
        }
        finally
        {
            if (HasActiveTransaction)
            {
                if (_currentTransaction != null)
                    await _currentTransaction.DisposeAsync();
                _currentTransaction = null;
            }
        }
    }

    public override int SaveChanges()
    {
        UpdateTime();
        return base.SaveChanges();
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        UpdateTime();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateTime();
        return await base.SaveChangesAsync(cancellationToken);
    }

    public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        UpdateTime();
        return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    public List<IDomainEvent> GetUncommitedEvents()
    {
        var result = new List<IDomainEvent>();
        // تمام entity هایی که event دارن رو پیدا کن
        var domainEntities = ChangeTracker
            .Entries<AggregateRoot>()
            .Where(x => x.Entity.UncommittedEvents.Any())
            .Select(x => x.Entity)
            .ToList();
        foreach (var aggregateRoot in domainEntities)
        {
            var events = aggregateRoot.UncommittedEvents.ToList();
            aggregateRoot.ClearEvents();
            result.AddRange(events);
        }

        return result;
    }

    private void UpdateTime()
    {
        var entries = ChangeTracker
            .Entries<AggregateRoot>()
            .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified)
             .Select(x => x.Entity);

        foreach (var entry in entries)
            entry.UpdatedAt = DateTime.UtcNow;
    }
}