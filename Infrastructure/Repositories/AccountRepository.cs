using FinancialTracker.Core.Application.Abstractions;
using FinancialTracker.Core.Domain;

namespace FinancialTracker.Infrastructure.Repositories;

/// <summary>
/// In-Memory repository for Account entities
/// </summary>
public class AccountRepository : IAccountRepository
{
    private readonly InMemoryStore _store;

    public AccountRepository(InMemoryStore store)
    {
        _store = store;
    }

    public Task<Account?> GetByIdAsync(string id)
    {
        _store.Accounts.TryGetValue(id, out var account);
        return Task.FromResult(account);
    }

    public Task<IEnumerable<Account>> GetAllAsync()
    {
        return Task.FromResult(_store.Accounts.Values.AsEnumerable());
    }

    public Task AddAsync(Account entity)
    {
        _store.Accounts[entity.Id] = entity;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Account entity)
    {
        _store.Accounts[entity.Id] = entity;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(string id)
    {
        _store.Accounts.TryRemove(id, out _);
        return Task.CompletedTask;
    }

    public Task<IEnumerable<Account>> GetAccountsByTypeAsync(string type)
    {
        // Placeholder for future typing system
        return Task.FromResult(_store.Accounts.Values.AsEnumerable());
    }
}

/// <summary>
/// In-Memory repository for Asset entities
/// </summary>
public class AssetRepository : IAssetRepository
{
    private readonly InMemoryStore _store;

    public AssetRepository(InMemoryStore store)
    {
        _store = store;
    }

    public Task<Asset?> GetByIdAsync(string id)
    {
        _store.Assets.TryGetValue(id, out var asset);
        return Task.FromResult(asset);
    }

    public Task<IEnumerable<Asset>> GetAllAsync()
    {
        return Task.FromResult(_store.Assets.Values.AsEnumerable());
    }

    public Task AddAsync(Asset entity)
    {
        _store.Assets[entity.Id] = entity;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Asset entity)
    {
        _store.Assets[entity.Id] = entity;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(string id)
    {
        _store.Assets.TryRemove(id, out _);
        return Task.CompletedTask;
    }

    public Task<decimal> GetTotalAssetsAsync()
    {
        var total = _store.Assets.Values.Sum(a => a.Balance);
        return Task.FromResult(total);
    }
}

/// <summary>
/// In-Memory repository for Liability entities
/// </summary>
public class LiabilityRepository : ILiabilityRepository
{
    private readonly InMemoryStore _store;

    public LiabilityRepository(InMemoryStore store)
    {
        _store = store;
    }

    public Task<Liability?> GetByIdAsync(string id)
    {
        _store.Liabilities.TryGetValue(id, out var liability);
        return Task.FromResult(liability);
    }

    public Task<IEnumerable<Liability>> GetAllAsync()
    {
        return Task.FromResult(_store.Liabilities.Values.AsEnumerable());
    }

    public Task AddAsync(Liability entity)
    {
        _store.Liabilities[entity.Id] = entity;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Liability entity)
    {
        _store.Liabilities[entity.Id] = entity;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(string id)
    {
        _store.Liabilities.TryRemove(id, out _);
        return Task.CompletedTask;
    }

    public Task<decimal> GetTotalLiabilitiesAsync()
    {
        var total = _store.Liabilities.Values.Sum(l => l.Balance);
        return Task.FromResult(total);
    }
}
