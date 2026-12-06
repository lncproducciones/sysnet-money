namespace SysnetMoney.Types.Budgets;

public sealed record BudgetDto(
    Guid Id,
    Guid CategoryId,
    string CategoryName,
    string CurrencyCode,
    decimal LimitAmount,
    int Year,
    int Month,
    string? Notes
);

public sealed record CreateBudgetRequest(
    Guid CategoryId,
    string CurrencyCode,
    decimal LimitAmount,
    int Year,
    int Month,
    string? Notes
);

public sealed record UpdateBudgetRequest(
    Guid Id,
    Guid CategoryId,
    string CurrencyCode,
    decimal LimitAmount,
    int Year,
    int Month,
    string? Notes,
    bool IsArchived
);

public sealed record BudgetProgressDto(
    Guid BudgetId,
    Guid CategoryId,
    string CategoryName,
    string? ColorHex,
    string CurrencyCode,
    decimal LimitAmount,
    decimal SpentAmount,
    decimal RemainingAmount,
    double UsagePercentage
);