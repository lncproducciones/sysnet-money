using SysnetMoney.Types.Scheduled;

namespace SysnetMoney.Service.Scheduled;

public interface IScheduledTransactionService
{
    Task<IReadOnlyList<ScheduledTransactionDto>> GetAllAsync(bool includeArchived = false, CancellationToken cancellationToken = default);
    Task<ScheduledTransactionDto> CreateAsync(CreateScheduledTransactionRequest request, CancellationToken cancellationToken = default);
    Task<ScheduledTransactionDto> UpdateAsync(UpdateScheduledTransactionRequest request, CancellationToken cancellationToken = default);
    Task ArchiveAsync(Guid id, CancellationToken cancellationToken = default);
    Task<int> ProcessDueAsync(DateTime? asOfDate = null, CancellationToken cancellationToken = default);
}