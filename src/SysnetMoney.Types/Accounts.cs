using SysnetMoney.Entities.Enums;

namespace SysnetMoney.Types.Accounts;

public sealed record AccountDto(
    Guid Id,
    string Name,
    AccountType Type,
    string CurrencyCode,
    decimal InitialBalance,
    decimal CurrentBalance,
    decimal? CreditLimit,
    string? InstitutionName,
    string? AccountNumber,
    string? WebsiteUrl,
    bool IsClosed,
    string? Notes,
    int SortOrder,
    bool IsArchived,
    DateTime UpdatedAtUtc
);

public sealed record CreateAccountRequest(
    string Name,
    AccountType Type,
    string CurrencyCode,
    decimal InitialBalance,
    decimal? CreditLimit = null,
    string? InstitutionName = null,
    string? AccountNumber = null,
    string? WebsiteUrl = null,
    bool IsClosed = false,
    string? Notes = null,
    int SortOrder = 0
);

public sealed record UpdateAccountRequest(
    Guid Id,
    string Name,
    AccountType Type,
    string CurrencyCode,
    decimal InitialBalance,
    decimal? CreditLimit,
    string? InstitutionName,
    string? AccountNumber,
    string? WebsiteUrl,
    bool IsClosed,
    string? Notes,
    int SortOrder,
    bool IsArchived
);

public sealed record AccountBalanceSummaryDto(
    string CurrencyCode,
    decimal TotalAssets,
    decimal TotalLiabilities,
    decimal NetWorth
);