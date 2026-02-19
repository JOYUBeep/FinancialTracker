using FinancialTracker.Core.Application.Abstractions;

namespace FinancialTracker.Infrastructure;

/// <summary>
/// Unit of Work implementation for coordinating repositories
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly InMemoryStore _store;
    private IAccountRepository? _accountRepository;
    private IAssetRepository? _assetRepository;
    private ILiabilityRepository? _liabilityRepository;
    private ITransactionRepository? _transactionRepository;
    private ICategoryRepository? _categoryRepository;
    private IBudgetRepository? _budgetRepository;

    public UnitOfWork(InMemoryStore store)
    {
        _store = store;
    }

    public IAccountRepository Accounts =>
        _accountRepository ??= new Repositories.AccountRepository(_store);

    public IAssetRepository Assets =>
        _assetRepository ??= new Repositories.AssetRepository(_store);

    public ILiabilityRepository Liabilities =>
        _liabilityRepository ??= new Repositories.LiabilityRepository(_store);

    public ITransactionRepository Transactions =>
        _transactionRepository ??= new Repositories.TransactionRepository(_store);

    public ICategoryRepository Categories =>
        _categoryRepository ??= new Repositories.CategoryRepository(_store);

    public IBudgetRepository Budgets =>
        _budgetRepository ??= new Repositories.BudgetRepository(_store);

    public Task<int> SaveChangesAsync()
    {
        // In-memory store auto-persists, so nothing to do here
        return Task.FromResult(1);
    }

    public Task BeginTransactionAsync()
    {
        // In-memory store doesn't support transactions, placeholder for future
        return Task.CompletedTask;
    }

    public Task CommitAsync()
    {
        // In-memory store doesn't support transactions, placeholder for future
        return Task.CompletedTask;
    }

    public Task RollbackAsync()
    {
        // In-memory store doesn't support transactions, placeholder for future
        return Task.CompletedTask;
    }

    public async ValueTask DisposeAsync()
    {
        // Clean up resources if needed
        await Task.CompletedTask;
    }
}
