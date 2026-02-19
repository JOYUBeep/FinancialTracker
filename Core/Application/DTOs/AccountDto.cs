using FinancialTracker.Core.Domain;

namespace FinancialTracker.Core.Application.DTOs;

/// <summary>
/// Data Transfer Object for Account creation/updates
/// </summary>
public class CreateAccountRequest
{
    public string Name { get; set; } = string.Empty;
    public string CurrencyCode { get; set; } = "USD";
    public decimal InitialBalance { get; set; } = 0m;
}

/// <summary>
/// Data Transfer Object for Account responses
/// </summary>
public class AccountDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string CurrencyCode { get; set; } = "USD";
    public decimal Balance { get; set; }
}

/// <summary>
/// Data Transfer Object for Account with transactions
/// </summary>
public class AccountDetailDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string CurrencyCode { get; set; } = "USD";
    public decimal Balance { get; set; }
    public List<TransactionDto> Transactions { get; set; } = new();
}
