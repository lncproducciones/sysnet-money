using System.Globalization;
using SysnetMoney.Data.Repositories;
using SysnetMoney.Entities.Enums;
using SysnetMoney.Service.Accounts;
using SysnetMoney.Types.Reports;

namespace SysnetMoney.Service.Reports;

public sealed class ReportService : IReportService
{
    private readonly IAccountRepository _accountRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IScheduledTransactionRepository _scheduledRepository;

    public ReportService(
        IAccountRepository accountRepository,
        ITransactionRepository transactionRepository,
        ICategoryRepository categoryRepository,
        IScheduledTransactionRepository scheduledRepository)
    {
        _accountRepository = accountRepository;
        _transactionRepository = transactionRepository;
        _categoryRepository = categoryRepository;
        _scheduledRepository = scheduledRepository;
    }

    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync(string? currencyCode = null, CancellationToken cancellationToken = default)
    {
        var accounts = (await _accountRepository.GetActiveAsync(cancellationToken)).ToList();
        var transactions = (await _transactionRepository.GetAllAsync(cancellationToken))
            .Where(t => !t.IsArchived)
            .ToList();

        var primaryCurrency = !string.IsNullOrWhiteSpace(currencyCode)
            ? currencyCode.Trim().ToUpperInvariant()
            : (accounts.FirstOrDefault()?.CurrencyCode ?? "USD");

        var matchingAccounts = accounts
            .Where(a => string.Equals(a.CurrencyCode, primaryCurrency, StringComparison.OrdinalIgnoreCase))
            .ToList();

        var matchingAccountIds = matchingAccounts.Select(a => a.Id).ToHashSet();

        var netWorth = matchingAccounts.Sum(a => AccountService.CalculateBalance(a, transactions));

        var now = DateTime.Today;
        var monthStart = new DateTime(now.Year, now.Month, 1);
        var monthEnd = monthStart.AddMonths(1).AddDays(-1);

        var monthTransactions = transactions
            .Where(t => t.Date.Date >= monthStart && t.Date.Date <= monthEnd && matchingAccountIds.Contains(t.AccountId))
            .ToList();

        var monthlyIncome = monthTransactions.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount);
        var monthlyExpense = monthTransactions.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);

        var pendingScheduled = (await _scheduledRepository.GetDueAsync(now, cancellationToken)).Count;

        return new DashboardSummaryDto(
            PrimaryCurrency: primaryCurrency,
            TotalNetWorth: netWorth,
            MonthlyIncome: monthlyIncome,
            MonthlyExpense: monthlyExpense,
            MonthlyNetCashFlow: monthlyIncome - monthlyExpense,
            ActiveAccountsCount: matchingAccounts.Count,
            PendingScheduledCount: pendingScheduled
        );
    }

    public async Task<IReadOnlyList<CashFlowPointDto>> GetMonthlyCashFlowAsync(int monthsCount = 6, string? currencyCode = null, CancellationToken cancellationToken = default)
    {
        var count = Math.Clamp(monthsCount, 1, 24);
        var accounts = (await _accountRepository.GetAllAsync(cancellationToken)).ToList();
        var currency = !string.IsNullOrWhiteSpace(currencyCode)
            ? currencyCode.Trim().ToUpperInvariant()
            : (accounts.FirstOrDefault(a => !a.IsArchived)?.CurrencyCode ?? "USD");

        var accountIds = accounts
            .Where(a => string.Equals(a.CurrencyCode, currency, StringComparison.OrdinalIgnoreCase))
            .Select(a => a.Id)
            .ToHashSet();

        var now = DateTime.Today;
        var firstMonth = new DateTime(now.Year, now.Month, 1).AddMonths(-(count - 1));
        var lastDay = new DateTime(now.Year, now.Month, 1).AddMonths(1).AddDays(-1);

        var transactions = (await _transactionRepository.GetByDateRangeAsync(firstMonth, lastDay, cancellationToken))
            .Where(t => accountIds.Contains(t.AccountId))
            .ToList();

        var culture = CultureInfo.CurrentCulture;
        var points = new List<CashFlowPointDto>(count);

        for (var i = 0; i < count; i++)
        {
            var periodStart = firstMonth.AddMonths(i);
            var periodEnd = periodStart.AddMonths(1).AddDays(-1);

            var periodTx = transactions.Where(t => t.Date.Date >= periodStart && t.Date.Date <= periodEnd);
            var income = periodTx.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount);
            var expense = periodTx.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);

            var label = periodStart.ToString("MMM yy", culture);
            points.Add(new CashFlowPointDto(
                Label: label,
                PeriodDate: periodStart,
                Income: income,
                Expense: expense,
                Net: income - expense
            ));
        }

        return points;
    }

    public async Task<IReadOnlyList<CategorySpendDto>> GetExpenseByCategoryAsync(int year, int month, string? currencyCode = null, CancellationToken cancellationToken = default)
    {
        var accounts = (await _accountRepository.GetAllAsync(cancellationToken)).ToList();
        var currency = !string.IsNullOrWhiteSpace(currencyCode)
            ? currencyCode.Trim().ToUpperInvariant()
            : (accounts.FirstOrDefault(a => !a.IsArchived)?.CurrencyCode ?? "USD");

        var accountIds = accounts
            .Where(a => string.Equals(a.CurrencyCode, currency, StringComparison.OrdinalIgnoreCase))
            .Select(a => a.Id)
            .ToHashSet();

        var categories = (await _categoryRepository.GetAllAsync(cancellationToken)).ToDictionary(c => c.Id);

        var startDate = new DateTime(year, month, 1);
        var endDate = startDate.AddMonths(1).AddDays(-1);

        var expenses = (await _transactionRepository.GetByDateRangeAsync(startDate, endDate, cancellationToken))
            .Where(t => t.Type == TransactionType.Expense && accountIds.Contains(t.AccountId))
            .ToList();

        var total = expenses.Sum(t => t.Amount);
        if (total <= 0)
        {
            return Array.Empty<CategorySpendDto>();
        }

        return expenses
            .GroupBy(t => t.CategoryId)
            .Select(g =>
            {
                var amount = g.Sum(x => x.Amount);
                var share = Math.Round((double)(amount / total) * 100d, 1);

                if (g.Key.HasValue && categories.TryGetValue(g.Key.Value, out var cat))
                {
                    return new CategorySpendDto(cat.Id, cat.Name, cat.ColorHex, currency, amount, share);
                }

                return new CategorySpendDto(null, "Sin categoría", "#6c757d", currency, amount, share);
            })
            .OrderByDescending(x => x.Amount)
            .ToList();
    }
}