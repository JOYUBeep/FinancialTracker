using System;

namespace FinancialTracker.Core.Domain;

public class Transaction
{
    public string Id { get; init; } = Guid.NewGuid().ToString();
    public TransactionKind Kind { get; set; }
    public string FromAccountId { get; set; } = string.Empty;
    public string ToAccountId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string CurrencyCode { get; set; } = "USD";
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public string CategoryId { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
}
