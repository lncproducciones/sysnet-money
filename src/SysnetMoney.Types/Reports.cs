namespace SysnetMoney.Types.Reports;

public sealed record DashboardSummaryDto(
    string PrimaryCurrency,
    decimal TotalNetWorth,
    decimal MonthlyIncome,
    decimal MonthlyExpense,
    decimal MonthlyNetCashFlow,
    int ActiveAccountsCount,
    int PendingScheduledCount
);

public sealed record CashFlowPointDto(
    string Label,
    DateTime PeriodDate,
    decimal Income,
    decimal Expense,
    decimal Net
);

public sealed record CategorySpendDto(
    Guid? CategoryId,
    string CategoryName,
    string? ColorHex,
    string CurrencyCode,
    decimal Amount,
    double SharePercentage
);