using System;

namespace FinancialTracker.Core.Domain;

public abstract class AssetOrLiability
{
    public string Id { get; init; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public decimal Balance { get; internal set; } = 0m;
    public Currency Currency { get; set; } = new("USD", 1m);
}
