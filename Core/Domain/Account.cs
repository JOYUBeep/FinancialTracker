using System;
using System.Collections.Generic;

namespace FinancialTracker.Core.Domain;

public class Account
{
    public string Id { get; init; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public Currency Currency { get; set; } = new("USD", 1m);
    public decimal Balance { get; internal set; } = 0m;
    public List<Transaction> Transactions { get; } = new();
}
