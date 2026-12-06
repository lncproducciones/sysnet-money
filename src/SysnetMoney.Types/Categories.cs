using SysnetMoney.Entities.Enums;

namespace SysnetMoney.Types.Categories;

public sealed record CategoryDto(
    Guid Id,
    string Name,
    CategoryKind Kind,
    Guid? ParentCategoryId,
    string? ParentCategoryName,
    string? ColorHex,
    string? Icon,
    bool IsArchived
);

public sealed record CreateCategoryRequest(
    string Name,
    CategoryKind Kind,
    Guid? ParentCategoryId,
    string? ColorHex,
    string? Icon
);

public sealed record UpdateCategoryRequest(
    Guid Id,
    string Name,
    CategoryKind Kind,
    Guid? ParentCategoryId,
    string? ColorHex,
    string? Icon,
    bool IsArchived
);