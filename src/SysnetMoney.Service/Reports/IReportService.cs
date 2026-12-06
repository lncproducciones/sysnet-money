using SysnetMoney.Types.Reports;

namespace SysnetMoney.Service.Reports;

public interface IReportService
{
    Task<DashboardSummaryDto> GetDashboardSummaryAsync(string? currencyCode = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CashFlowPointDto>> GetMonthlyCashFlowAsync(int monthsCount = 6, string? currencyCode = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CategorySpendDto>> GetExpenseByCategoryAsync(int year, int month, string? currencyCode = null, CancellationToken cancellationToken = default);
}