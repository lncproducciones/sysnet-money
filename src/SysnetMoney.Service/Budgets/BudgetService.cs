using SysnetMoney.Data.Repositories;
using SysnetMoney.Entities.Budgets;
using SysnetMoney.Entities.Enums;
using SysnetMoney.Types.Budgets;

namespace SysnetMoney.Service.Budgets;

public sealed class BudgetService : IBudgetService
{
    private readonly IBudgetRepository _budgetRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly IAccountRepository _accountRepository;

    public BudgetService(
        IBudgetRepository budgetRepository,
        ICategoryRepository categoryRepository,
        ITransactionRepository transactionRepository,
        IAccountRepository accountRepository)
    {
        _budgetRepository = budgetRepository;
        _categoryRepository = categoryRepository;
        _transactionRepository = transactionRepository;
        _accountRepository = accountRepository;
    }

    public async Task<IReadOnlyList<BudgetDto>> GetByPeriodAsync(int year, int month, CancellationToken cancellationToken = default)
    {
        var budgets = await _budgetRepository.GetByPeriodAsync(year, month, cancellationToken);
        var categories = (await _categoryRepository.GetAllAsync(cancellationToken)).ToDictionary(c => c.Id);

        return budgets
            .Select(b =>
            {
                categories.TryGetValue(b.CategoryId, out var cat);
                return new BudgetDto(
                    Id: b.Id,
                    CategoryId: b.CategoryId,
                    CategoryName: cat?.Name ?? "Categoría desconocida",
                    CurrencyCode: b.CurrencyCode,
                    LimitAmount: b.LimitAmount,
                    Year: b.Year,
                    Month: b.Month,
                    Notes: b.Notes
                );
            })
            .OrderBy(b => b.CategoryName)
            .ToList();
    }

    public async Task<IReadOnlyList<BudgetProgressDto>> GetProgressAsync(int year, int month, CancellationToken cancellationToken = default)
    {
        var budgets = await _budgetRepository.GetByPeriodAsync(year, month, cancellationToken);
        var categories = (await _categoryRepository.GetAllAsync(cancellationToken)).ToDictionary(c => c.Id);
        var accounts = (await _accountRepository.GetAllAsync(cancellationToken)).ToDictionary(a => a.Id);

        var startDate = new DateTime(year, month, 1);
        var endDate = startDate.AddMonths(1).AddDays(-1);
        var expenses = (await _transactionRepository.GetByDateRangeAsync(startDate, endDate, cancellationToken))
            .Where(t => t.Type == TransactionType.Expense && t.CategoryId.HasValue)
            .ToList();

        return budgets
            .Select(b =>
            {
                categories.TryGetValue(b.CategoryId, out var cat);
                var spent = expenses
                    .Where(t => t.CategoryId == b.CategoryId &&
                                accounts.TryGetValue(t.AccountId, out var acc) &&
                                string.Equals(acc.CurrencyCode, b.CurrencyCode, StringComparison.OrdinalIgnoreCase))
                    .Sum(t => t.Amount);

                var remaining = b.LimitAmount - spent;
                var percentage = b.LimitAmount > 0 ? Math.Round((double)(spent / b.LimitAmount) * 100d, 1) : 0d;

                return new BudgetProgressDto(
                    BudgetId: b.Id,
                    CategoryId: b.CategoryId,
                    CategoryName: cat?.Name ?? "Categoría desconocida",
                    ColorHex: cat?.ColorHex,
                    CurrencyCode: b.CurrencyCode,
                    LimitAmount: b.LimitAmount,
                    SpentAmount: spent,
                    RemainingAmount: remaining,
                    UsagePercentage: percentage
                );
            })
            .OrderByDescending(p => p.UsagePercentage)
            .ThenBy(p => p.CategoryName)
            .ToList();
    }

    public async Task<BudgetDto> CreateAsync(CreateBudgetRequest request, CancellationToken cancellationToken = default)
    {
        ValidateBudget(request.LimitAmount, request.Year, request.Month, request.CurrencyCode);

        var entity = new Budget
        {
            CategoryId = request.CategoryId,
            CurrencyCode = request.CurrencyCode.Trim().ToUpperInvariant(),
            LimitAmount = request.LimitAmount,
            Year = request.Year,
            Month = request.Month,
            Notes = request.Notes?.Trim()
        };

        await _budgetRepository.UpsertAsync(entity, cancellationToken);
        var list = await GetByPeriodAsync(request.Year, request.Month, cancellationToken);
        return list.First(b => b.Id == entity.Id);
    }

    public async Task<BudgetDto> UpdateAsync(UpdateBudgetRequest request, CancellationToken cancellationToken = default)
    {
        ValidateBudget(request.LimitAmount, request.Year, request.Month, request.CurrencyCode);

        var entity = await _budgetRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"No se encontró el presupuesto con Id {request.Id}.");

        entity.CategoryId = request.CategoryId;
        entity.CurrencyCode = request.CurrencyCode.Trim().ToUpperInvariant();
        entity.LimitAmount = request.LimitAmount;
        entity.Year = request.Year;
        entity.Month = request.Month;
        entity.Notes = request.Notes?.Trim();
        entity.IsArchived = request.IsArchived;

        await _budgetRepository.UpsertAsync(entity, cancellationToken);
        var list = await GetByPeriodAsync(request.Year, request.Month, cancellationToken);
        return list.First(b => b.Id == entity.Id);
    }

    public async Task ArchiveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _budgetRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"No se encontró el presupuesto con Id {id}.");

        entity.IsArchived = true;
        await _budgetRepository.UpsertAsync(entity, cancellationToken);
    }

    private static void ValidateBudget(decimal limitAmount, int year, int month, string currencyCode)
    {
        if (limitAmount <= 0)
        {
            throw new ArgumentException("El límite del presupuesto debe ser mayor que cero.", nameof(limitAmount));
        }

        if (month < 1 || month > 12)
        {
            throw new ArgumentOutOfRangeException(nameof(month), "El mes debe estar entre 1 y 12.");
        }

        if (year < 2000 || year > 2100)
        {
            throw new ArgumentOutOfRangeException(nameof(year), "El año indicado no es válido.");
        }

        if (string.IsNullOrWhiteSpace(currencyCode))
        {
            throw new ArgumentException("El código de moneda es obligatorio.", nameof(currencyCode));
        }
    }
}