using SysnetMoney.Entities.Common;

namespace SysnetMoney.Entities.Payees;

public sealed class Payee : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public Guid? DefaultCategoryId { get; set; }
    public string? Notes { get; set; }
}