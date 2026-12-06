using SysnetMoney.Entities.Common;

namespace SysnetMoney.Entities.Budgets;

public sealed class Budget : AuditableEntity
{
    public Guid CategoryId { get; set; }
    public string CurrencyCode { get; set; } = "USD";
    public decimal LimitAmount { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
    public string? Notes { get; set; }
}