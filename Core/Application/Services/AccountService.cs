using FinancialTracker.Core.Application.Abstractions;
using FinancialTracker.Core.Application.DTOs;
using FinancialTracker.Core.Domain;

namespace FinancialTracker.Core.Application.Services;

/// <summary>
/// Service for managing accounts
/// </summary>
public interface IAccountService
{
    Task<AccountDto> CreateAccountAsync(CreateAccountRequest request);
    Task<AccountDto?> GetAccountAsync(string id);
    Task<IEnumerable<AccountDto>> GetAllAccountsAsync();
    Task<AccountDetailDto?> GetAccountDetailsAsync(string id);
    Task UpdateAccountAsync(string id, CreateAccountRequest request);
    Task DeleteAccountAsync(string id);
}

/// <summary>
/// Account service implementation
/// </summary>
public class AccountService : IAccountService
{
    private readonly IUnitOfWork _unitOfWork;

    public AccountService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<AccountDto> CreateAccountAsync(CreateAccountRequest request)
    {
        var account = new Account
        {
            Name = request.Name,
            Currency = new Currency(request.CurrencyCode),
            Balance = request.InitialBalance
        };

        await _unitOfWork.Accounts.AddAsync(account);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(account);
    }

    public async Task<AccountDto?> GetAccountAsync(string id)
    {
        var account = await _unitOfWork.Accounts.GetByIdAsync(id);
        return account == null ? null : MapToDto(account);
    }

    public async Task<IEnumerable<AccountDto>> GetAllAccountsAsync()
    {
        var accounts = await _unitOfWork.Accounts.GetAllAsync();
        return accounts.Select(MapToDto);
    }

    public async Task<AccountDetailDto?> GetAccountDetailsAsync(string id)
    {
        var account = await _unitOfWork.Accounts.GetByIdAsync(id);
        if (account == null)
            return null;

        var transactions = await _unitOfWork.Transactions.GetTransactionsByAccountAsync(id);

        return new AccountDetailDto
        {
            Id = account.Id,
            Name = account.Name,
            CurrencyCode = account.Currency.Code,
            Balance = account.Balance,
            Transactions = transactions.Select(t => MapTransactionToDto(t)).ToList()
        };
    }

    public async Task UpdateAccountAsync(string id, CreateAccountRequest request)
    {
        var account = await _unitOfWork.Accounts.GetByIdAsync(id);
        if (account == null)
            throw new InvalidOperationException($"Account {id} not found.");

        account.Name = request.Name;
        account.Currency = new Currency(request.CurrencyCode);

        await _unitOfWork.Accounts.UpdateAsync(account);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAccountAsync(string id)
    {
        await _unitOfWork.Accounts.DeleteAsync(id);
        await _unitOfWork.SaveChangesAsync();
    }

    private AccountDto MapToDto(Account account)
    {
        return new AccountDto
        {
            Id = account.Id,
            Name = account.Name,
            CurrencyCode = account.Currency.Code,
            Balance = account.Balance
        };
    }

    private TransactionDto MapTransactionToDto(Transaction transaction)
    {
        return new TransactionDto
        {
            Id = transaction.Id,
            Kind = transaction.Kind,
            FromAccountId = transaction.FromAccountId,
            ToAccountId = transaction.ToAccountId,
            Amount = transaction.Amount,
            CurrencyCode = transaction.CurrencyCode,
            Date = transaction.Date,
            CategoryId = transaction.CategoryId,
            Note = transaction.Note
        };
    }
}
