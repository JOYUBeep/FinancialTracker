using FinancialTracker.Core.Application.Abstractions;
using FinancialTracker.Core.Domain;

namespace FinancialTracker.Infrastructure.Repositories;

/// <summary>
/// In-Memory repository for Transaction entities
/// </summary>
public class TransactionRepository : ITransactionRepository
{
    private readonly InMemoryStore _store;

    public TransactionRepository(InMemoryStore store)
    {
        _store = store;
    }

    public Task<Transaction?> GetByIdAsync(string id)
    {
        var transaction = _store.Transactions.FirstOrDefault(t => t.Id == id);
        return Task.FromResult(transaction);
    }

    public Task<IEnumerable<Transaction>> GetAllAsync()
    {
        return Task.FromResult(_store.Transactions.AsEnumerable());
    }

    public Task AddAsync(Transaction entity)
    {
        _store.Transactions.Add(entity);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Transaction entity)
    {
        var index = _store.Transactions.FindIndex(t => t.Id == entity.Id);
        if (index >= 0)
            _store.Transactions[index] = entity;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(string id)
    {
        var transaction = _store.Transactions.FirstOrDefault(t => t.Id == id);
        if (transaction != null)
            _store.Transactions.Remove(transaction);
        return Task.CompletedTask;
    }

    public Task<IEnumerable<Transaction>> GetTransactionsByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        var result = _store.Transactions
            .Where(t => t.Date >= startDate && t.Date <= endDate)
            .OrderByDescending(t => t.Date);
        return Task.FromResult(result.AsEnumerable());
    }

    public Task<IEnumerable<Transaction>> GetTransactionsByCategoryAsync(string categoryId)
    {
        var result = _store.Transactions
            .Where(t => t.CategoryId == categoryId)
            .OrderByDescending(t => t.Date);
        return Task.FromResult(result.AsEnumerable());
    }

    public Task<IEnumerable<Transaction>> GetTransactionsByAccountAsync(string accountId)
    {
        var result = _store.Transactions
            .Where(t => t.FromAccountId == accountId || t.ToAccountId == accountId)
            .OrderByDescending(t => t.Date);
        return Task.FromResult(result.AsEnumerable());
    }
}

/// <summary>
/// In-Memory repository for Category entities
/// </summary>
public class CategoryRepository : ICategoryRepository
{
    private readonly InMemoryStore _store;

    public CategoryRepository(InMemoryStore store)
    {
        _store = store;
    }

    public Task<Category?> GetByIdAsync(string id)
    {
        _store.Categories.TryGetValue(id, out var category);
        return Task.FromResult(category);
    }

    public Task<IEnumerable<Category>> GetAllAsync()
    {
        return Task.FromResult(_store.Categories.Values.AsEnumerable());
    }

    public Task AddAsync(Category entity)
    {
        _store.Categories[entity.Id] = entity;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Category entity)
    {
        _store.Categories[entity.Id] = entity;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(string id)
    {
        _store.Categories.TryRemove(id, out _);
        return Task.CompletedTask;
    }

    public Task<Category?> GetByNameAsync(string name)
    {
        var category = _store.Categories.Values.FirstOrDefault(c => c.Name == name);
        return Task.FromResult(category);
    }
}

/// <summary>
/// In-Memory repository for Budget entities
/// </summary>
public class BudgetRepository : IBudgetRepository
{
    private readonly InMemoryStore _store;

    public BudgetRepository(InMemoryStore store)
    {
        _store = store;
    }

    public Task<Budget?> GetByIdAsync(string id)
    {
        var budget = _store.Budgets.FirstOrDefault(b => b.CategoryId == id);
        return Task.FromResult(budget);
    }

    public Task<IEnumerable<Budget>> GetAllAsync()
    {
        return Task.FromResult(_store.Budgets.AsEnumerable());
    }

    public Task AddAsync(Budget entity)
    {
        _store.Budgets.Add(entity);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Budget entity)
    {
        var index = _store.Budgets.FindIndex(b => b.CategoryId == entity.CategoryId);
        if (index >= 0)
            _store.Budgets[index] = entity;
        else
            _store.Budgets.Add(entity);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(string id)
    {
        var budget = _store.Budgets.FirstOrDefault(b => b.CategoryId == id);
        if (budget != null)
            _store.Budgets.Remove(budget);
        return Task.CompletedTask;
    }

    public Task<Budget?> GetBudgetByCategoryAsync(string categoryId)
    {
        return GetByIdAsync(categoryId);
    }
}
