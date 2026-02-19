namespace FinancialTracker.Core.Domain;

public class Budget
{
    public string CategoryId { get; set; } = string.Empty;
    public decimal MonthlyLimit { get; set; }
}
