using SysnetMoney.Types.Payees;

namespace SysnetMoney.Service.Payees;

public interface IPayeeService
{
    Task<IReadOnlyList<PayeeDto>> GetAllAsync(bool includeArchived = false, CancellationToken cancellationToken = default);
    Task<PayeeDto> CreateAsync(CreatePayeeRequest request, CancellationToken cancellationToken = default);
    Task<PayeeDto> UpdateAsync(UpdatePayeeRequest request, CancellationToken cancellationToken = default);
    Task ArchiveAsync(Guid id, CancellationToken cancellationToken = default);
}