using SysnetMoney.Data.Repositories;
using SysnetMoney.Entities.Accounts;
using SysnetMoney.Entities.Enums;
using SysnetMoney.Entities.Transactions;
using SysnetMoney.Types.Accounts;

namespace SysnetMoney.Service.Accounts;

public sealed class AccountService : IAccountService
{
    private readonly IAccountRepository _accountRepository;
    private readonly ITransactionRepository _transactionRepository;

    public AccountService(IAccountRepository accountRepository, ITransactionRepository transactionRepository)
    {
        _accountRepository = accountRepository;
        _transactionRepository = transactionRepository;
    }

    public async Task<IReadOnlyList<AccountDto>> GetAllAsync(bool includeArchived = false, CancellationToken cancellationToken = default)
    {
        var accounts = await _accountRepository.GetAllAsync(cancellationToken);
        var transactions = await _transactionRepository.GetAllAsync(cancellationToken);

        var filtered = includeArchived
            ? accounts
            : accounts.Where(a => !a.IsArchived);

        return filtered
            .OrderBy(a => a.SortOrder)
            .ThenBy(a => a.Name)
            .Select(a => MapToDto(a, CalculateBalance(a, transactions)))
            .ToList();
    }

    public async Task<AccountDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var account = await _accountRepository.GetByIdAsync(id, cancellationToken);
        if (account is null)
        {
            return null;
        }

        var transactions = await _transactionRepository.GetAllAsync(cancellationToken);
        return MapToDto(account, CalculateBalance(account, transactions));
    }

    public async Task<AccountDto> CreateAsync(CreateAccountRequest request, CancellationToken cancellationToken = default)
    {
        ValidateAccountRequest(request.Name, request.CurrencyCode, request.CreditLimit);

        var now = DateTime.UtcNow;
        var entity = new Account
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Type = request.Type,
            CurrencyCode = NormalizeCurrency(request.CurrencyCode),
            InitialBalance = request.InitialBalance,
            CreditLimit = request.CreditLimit,
            InstitutionName = NormalizeOptional(request.InstitutionName),
            AccountNumber = NormalizeOptional(request.AccountNumber),
            WebsiteUrl = NormalizeOptional(request.WebsiteUrl),
            IsClosed = request.IsClosed,
            Notes = NormalizeOptional(request.Notes),
            SortOrder = request.SortOrder,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        await _accountRepository.UpsertAsync(entity, cancellationToken);
        var transactions = await _transactionRepository.GetAllAsync(cancellationToken);
        return MapToDto(entity, CalculateBalance(entity, transactions));
    }

    public async Task<AccountDto> UpdateAsync(UpdateAccountRequest request, CancellationToken cancellationToken = default)
    {
        ValidateAccountRequest(request.Name, request.CurrencyCode, request.CreditLimit);

        var entity = await _accountRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"No se encontró la cuenta con Id {request.Id}.");

        entity.Name = request.Name.Trim();
        entity.Type = request.Type;
        entity.CurrencyCode = NormalizeCurrency(request.CurrencyCode);
        entity.InitialBalance = request.InitialBalance;
        entity.CreditLimit = request.CreditLimit;
        entity.InstitutionName = NormalizeOptional(request.InstitutionName);
        entity.AccountNumber = NormalizeOptional(request.AccountNumber);
        entity.WebsiteUrl = NormalizeOptional(request.WebsiteUrl);
        entity.IsClosed = request.IsClosed;
        entity.Notes = NormalizeOptional(request.Notes);
        entity.SortOrder = request.SortOrder;
        entity.IsArchived = request.IsArchived;
        entity.UpdatedAtUtc = DateTime.UtcNow;

        await _accountRepository.UpsertAsync(entity, cancellationToken);
        var transactions = await _transactionRepository.GetAllAsync(cancellationToken);
        return MapToDto(entity, CalculateBalance(entity, transactions));
    }

    public async Task ArchiveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _accountRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"No se encontró la cuenta con Id {id}.");

        entity.IsArchived = true;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        await _accountRepository.UpsertAsync(entity, cancellationToken);
    }

    public async Task<IReadOnlyList<AccountBalanceSummaryDto>> GetBalancesByCurrencyAsync(CancellationToken cancellationToken = default)
    {
        var accounts = await GetAllAsync(includeArchived: false, cancellationToken);

        return accounts
            .GroupBy(a => a.CurrencyCode)
            .Select(g =>
            {
                var assets = g.Where(a => a.CurrentBalance >= 0 && a.Type != AccountType.CreditCard).Sum(a => a.CurrentBalance);
                var liabilities = g.Where(a => a.Type == AccountType.CreditCard || a.CurrentBalance < 0)
                    .Sum(a => Math.Abs(a.CurrentBalance));

                return new AccountBalanceSummaryDto(
                    CurrencyCode: g.Key,
                    TotalAssets: assets,
                    TotalLiabilities: liabilities,
                    NetWorth: assets - liabilities
                );
            })
            .OrderBy(s => s.CurrencyCode)
            .ToList();
    }

    public static decimal CalculateBalance(Account account, IEnumerable<Transaction> allTransactions)
    {
        var balance = account.InitialBalance;

        foreach (var tx in allTransactions.Where(t => !t.IsArchived))
        {
            if (tx.AccountId == account.Id)
            {
                balance += tx.Type switch
                {
                    TransactionType.Income => tx.Amount,
                    TransactionType.Expense => -tx.Amount,
                    TransactionType.Transfer => -tx.Amount,
                    _ => 0m
                };
            }

            if (tx.Type == TransactionType.Transfer && tx.DestinationAccountId == account.Id)
            {
                balance += tx.Amount;
            }
        }

        return balance;
    }

    private static void ValidateAccountRequest(string name, string currencyCode, decimal? creditLimit)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("El nombre de la cuenta es obligatorio.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(currencyCode))
        {
            throw new ArgumentException("El código de moneda es obligatorio.", nameof(currencyCode));
        }

        if (creditLimit.HasValue && creditLimit.Value < 0)
        {
            throw new ArgumentException("El límite de crédito no puede ser negativo.", nameof(creditLimit));
        }
    }

    private static string? NormalizeOptional(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string NormalizeCurrency(string currencyCode)
        => currencyCode.Trim().ToUpperInvariant();

    private static AccountDto MapToDto(Account account, decimal currentBalance) => new(
        Id: account.Id,
        Name: account.Name,
        Type: account.Type,
        CurrencyCode: account.CurrencyCode,
        InitialBalance: account.InitialBalance,
        CurrentBalance: currentBalance,
        CreditLimit: account.CreditLimit,
        InstitutionName: account.InstitutionName,
        AccountNumber: account.AccountNumber,
        WebsiteUrl: account.WebsiteUrl,
        IsClosed: account.IsClosed,
        Notes: account.Notes,
        SortOrder: account.SortOrder,
        IsArchived: account.IsArchived,
        UpdatedAtUtc: account.UpdatedAtUtc
    );
}