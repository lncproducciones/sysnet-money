using SysnetMoney.Entities.Enums;

namespace SysnetMoney.Types.Scheduled;

public sealed record ScheduledTransactionDto(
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
    string Description,
    RecurrenceFrequency Frequency,
    int Interval,
    DateTime StartDate,
    DateTime NextRunDate,
    DateTime? EndDate,
    bool IsActive,
    bool AutoPost
);

public sealed record CreateScheduledTransactionRequest(
    Guid AccountId,
    Guid? DestinationAccountId,
    Guid? CategoryId,
    Guid? PayeeId,
    TransactionType Type,
    decimal Amount,
    string Description,
    RecurrenceFrequency Frequency,
    int Interval,
    DateTime StartDate,
    DateTime? EndDate,
    bool IsActive = true,
    bool AutoPost = true
);

public sealed record UpdateScheduledTransactionRequest(
    Guid Id,
    Guid AccountId,
    Guid? DestinationAccountId,
    Guid? CategoryId,
    Guid? PayeeId,
    TransactionType Type,
    decimal Amount,
    string Description,
    RecurrenceFrequency Frequency,
    int Interval,
    DateTime StartDate,
    DateTime NextRunDate,
    DateTime? EndDate,
    bool IsActive,
    bool AutoPost
);