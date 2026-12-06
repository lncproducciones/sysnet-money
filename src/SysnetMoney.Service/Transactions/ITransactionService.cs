using SysnetMoney.Types.Transactions;

namespace SysnetMoney.Service.Transactions;

public interface ITransactionService
{
    Task<PagedTransactionsResultDto> GetPagedAsync(TransactionFilterDto filter, CancellationToken cancellationToken = default);
    Task<TransactionDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TransactionDto> CreateAsync(CreateTransactionRequest request, CancellationToken cancellationToken = default);
    Task<TransactionDto> UpdateAsync(UpdateTransactionRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}