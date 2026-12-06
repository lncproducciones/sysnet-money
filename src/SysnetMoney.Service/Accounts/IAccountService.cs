using SysnetMoney.Types.Accounts;

namespace SysnetMoney.Service.Accounts;

public interface IAccountService
{
    Task<IReadOnlyList<AccountDto>> GetAllAsync(bool includeArchived = false, CancellationToken cancellationToken = default);
    Task<AccountDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<AccountDto> CreateAsync(CreateAccountRequest request, CancellationToken cancellationToken = default);
    Task<AccountDto> UpdateAsync(UpdateAccountRequest request, CancellationToken cancellationToken = default);
    Task ArchiveAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AccountBalanceSummaryDto>> GetBalancesByCurrencyAsync(CancellationToken cancellationToken = default);
}