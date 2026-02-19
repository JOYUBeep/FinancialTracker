using System.Collections.Concurrent;
using FinancialTracker.Core.Domain;

namespace FinancialTracker.Infrastructure;

public class InMemoryStore
{
    public ConcurrentDictionary<string, Account> Accounts { get; } = new();
    public ConcurrentDictionary<string, Asset> Assets { get; } = new();
    public ConcurrentDictionary<string, Liability> Liabilities { get; } = new();
    public ConcurrentDictionary<string, Category> Categories { get; } = new();
    public List<Transaction> Transactions { get; } = new();
    public List<Budget> Budgets { get; } = new();

    public InMemoryStore()
    {
        // Seed a default account and categories
        var acc = new Account { Name = "Checking", Balance = 1000m };
        Accounts[acc.Id] = acc;

        var cat = new Category("c1","General");
        Categories[cat.Id] = cat;
    }
}
