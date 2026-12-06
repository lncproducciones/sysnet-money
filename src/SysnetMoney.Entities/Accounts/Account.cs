using SysnetMoney.Entities.Common;
using SysnetMoney.Entities.Enums;

namespace SysnetMoney.Entities.Accounts;

public sealed class Account : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public AccountType Type { get; set; } = AccountType.Checking;
    public string CurrencyCode { get; set; } = "USD";
    public decimal InitialBalance { get; set; }
    public decimal? CreditLimit { get; set; }
    public string? InstitutionName { get; set; }
    public string? AccountNumber { get; set; }
    public string? WebsiteUrl { get; set; }
    public bool IsClosed { get; set; }
    public string? Notes { get; set; }
    public int SortOrder { get; set; }
}