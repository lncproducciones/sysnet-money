using SysnetMoney.Entities.Common;
using SysnetMoney.Entities.Enums;

namespace SysnetMoney.Entities.Transactions;

public sealed class Transaction : AuditableEntity
{
    public Guid AccountId { get; set; }
    public Guid? DestinationAccountId { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? PayeeId { get; set; }

    public TransactionType Type { get; set; } = TransactionType.Expense;
    public decimal Amount { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;
    public string Description { get; set; } = string.Empty;
    public string? Reference { get; set; }
    public bool IsReconciled { get; set; }
    public Guid? ScheduledTransactionId { get; set; }
}