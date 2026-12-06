using SysnetMoney.Entities.Enums;

namespace SysnetMoney.Types.Transactions;

public sealed record TransactionDto(
    Guid Id,
    Guid AccountId,
    string AccountName,
    string CurrencyCode,
    Guid? DestinationAccountId,
    string? DestinationAccountName,
    Guid? CategoryId,
    string? CategoryName,
    Guid? PayeeId,
    string? PayeeName,
    TransactionType Type,
    decimal Amount,
    DateTime Date,
    string Description,
    string? Reference,
    bool IsReconciled,
    Guid? ScheduledTransactionId,
    DateTime UpdatedAtUtc
);

public sealed record CreateTransactionRequest(
    Guid AccountId,
    Guid? DestinationAccountId,
    Guid? CategoryId,
    Guid? PayeeId,
    TransactionType Type,
    decimal Amount,
    DateTime Date,
    string Description,
    string? Reference,
    bool IsReconciled = false
);

public sealed record UpdateTransactionRequest(
    Guid Id,
    Guid AccountId,
    Guid? DestinationAccountId,
    Guid? CategoryId,
    Guid? PayeeId,
    TransactionType Type,
    decimal Amount,
    DateTime Date,
    string Description,
    string? Reference,
    bool IsReconciled
);

public sealed record TransactionFilterDto(
    Guid? AccountId = null,
    Guid? CategoryId = null,
    Guid? PayeeId = null,
    TransactionType? Type = null,
    DateTime? FromDate = null,
    DateTime? ToDate = null,
    string? SearchText = null,
    bool? OnlyUnreconciled = null,
    int Page = 1,
    int PageSize = 25
);

public sealed record PagedTransactionsResultDto(
    IReadOnlyList<TransactionDto> Items,
    int TotalCount,
    int Page,
    int PageSize,
    decimal TotalIncome,
    decimal TotalExpense
);