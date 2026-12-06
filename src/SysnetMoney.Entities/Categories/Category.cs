using SysnetMoney.Entities.Common;
using SysnetMoney.Entities.Enums;

namespace SysnetMoney.Entities.Categories;

public sealed class Category : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public CategoryKind Kind { get; set; } = CategoryKind.Expense;
    public Guid? ParentCategoryId { get; set; }
    public string? ColorHex { get; set; }
    public string? Icon { get; set; }
}