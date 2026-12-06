namespace SysnetMoney.Types.Payees;

public sealed record PayeeDto(
    Guid Id,
    string Name,
    Guid? DefaultCategoryId,
    string? DefaultCategoryName,
    string? Notes,
    bool IsArchived
);

public sealed record CreatePayeeRequest(
    string Name,
    Guid? DefaultCategoryId,
    string? Notes
);

public sealed record UpdatePayeeRequest(
    Guid Id,
    string Name,
    Guid? DefaultCategoryId,
    string? Notes,
    bool IsArchived
);