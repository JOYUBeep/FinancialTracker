using FinancialTracker.Core.Domain;

namespace FinancialTracker.Core.Application.Abstractions;

/// <summary>
/// Generic repository interface for aggregate roots
/// </summary>
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(string id);
    Task<IEnumerable<T>> GetAllAsync();
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(string id);
}

/// <summary>
/// Account-specific repository with custom queries
/// </summary>
public interface IAccountRepository : IRepository<Account>
{
    Task<IEnumerable<Account>> GetAccountsByTypeAsync(string type);
}

/// <summary>
/// Asset-specific repository with custom queries
/// </summary>
public interface IAssetRepository : IRepository<Asset>
{
    Task<decimal> GetTotalAssetsAsync();
}

/// <summary>
/// Liability-specific repository with custom queries
/// </summary>
public interface ILiabilityRepository : IRepository<Liability>
{
    Task<decimal> GetTotalLiabilitiesAsync();
}

/// <summary>
/// Transaction repository with custom queries
/// </summary>
public interface ITransactionRepository : IRepository<Transaction>
{
    Task<IEnumerable<Transaction>> GetTransactionsByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<IEnumerable<Transaction>> GetTransactionsByCategoryAsync(string categoryId);
    Task<IEnumerable<Transaction>> GetTransactionsByAccountAsync(string accountId);
}

/// <summary>
/// Category repository
/// </summary>
public interface ICategoryRepository : IRepository<Category>
{
    Task<Category?> GetByNameAsync(string name);
}

/// <summary>
/// Budget repository
/// </summary>
public interface IBudgetRepository : IRepository<Budget>
{
    Task<Budget?> GetBudgetByCategoryAsync(string categoryId);
}

/// <summary>
/// Unit of Work pattern for coordinating repositories
/// </summary>
public interface IUnitOfWork : IAsyncDisposable
{
    IAccountRepository Accounts { get; }
    IAssetRepository Assets { get; }
    ILiabilityRepository Liabilities { get; }
    ITransactionRepository Transactions { get; }
    ICategoryRepository Categories { get; }
    IBudgetRepository Budgets { get; }
    
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitAsync();
    Task RollbackAsync();
}
