using SysnetMoney.Types.Budgets;

namespace SysnetMoney.Service.Budgets;

public interface IBudgetService
{
    Task<IReadOnlyList<BudgetDto>> GetByPeriodAsync(int year, int month, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BudgetProgressDto>> GetProgressAsync(int year, int month, CancellationToken cancellationToken = default);
    Task<BudgetDto> CreateAsync(CreateBudgetRequest request, CancellationToken cancellationToken = default);
    Task<BudgetDto> UpdateAsync(UpdateBudgetRequest request, CancellationToken cancellationToken = default);
    Task ArchiveAsync(Guid id, CancellationToken cancellationToken = default);
}