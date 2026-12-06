namespace SysnetMoney.Types.Currencies;

public sealed record CurrencyDto(
    Guid Id,
    string Code,
    string Name,
    string Symbol,
    decimal RateToUsd,
    bool IsDefault,
    bool IsArchived
);

public sealed record CreateCurrencyRequest(
    string Code,
    string Name,
    string Symbol,
    decimal RateToUsd,
    bool IsDefault = false
);

public sealed record UpdateCurrencyRequest(
    Guid Id,
    string Code,
    string Name,
    string Symbol,
    decimal RateToUsd,
    bool IsDefault,
    bool IsArchived
);