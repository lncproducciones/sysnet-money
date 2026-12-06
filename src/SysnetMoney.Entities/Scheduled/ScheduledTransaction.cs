using SysnetMoney.Entities.Common;
using SysnetMoney.Entities.Enums;

namespace SysnetMoney.Entities.Scheduled;

public sealed class ScheduledTransaction : AuditableEntity
{
    public Guid AccountId { get; set; }
    public Guid? DestinationAccountId { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? PayeeId { get; set; }

    public TransactionType Type { get; set; } = TransactionType.Expense;
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;

    public RecurrenceFrequency Frequency { get; set; } = RecurrenceFrequency.Monthly;
    public int Interval { get; set; } = 1;
    public DateTime StartDate { get; set; } = DateTime.Today;
    public DateTime NextRunDate { get; set; } = DateTime.Today;
    public DateTime? EndDate { get; set; }
    public bool IsActive { get; set; } = true;
    public bool AutoPost { get; set; } = true;
}