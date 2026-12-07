using Microsoft.Extensions.DependencyInjection;
using SysnetMoney.Service.Accounts;
using SysnetMoney.Service.Backups;
using SysnetMoney.Service.Budgets;
using SysnetMoney.Service.Categories;
using SysnetMoney.Service.Currencies;
using SysnetMoney.Service.Payees;
using SysnetMoney.Service.Reports;
using SysnetMoney.Service.Scheduled;
using SysnetMoney.Service.Shopping;
using SysnetMoney.Service.Transactions;
using SysnetMoney.Service.UserProfile;

namespace SysnetMoney.Service;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSysnetMoneyService(this IServiceCollection services)
    {
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IPayeeService, PayeeService>();
        services.AddScoped<ITransactionService, TransactionService>();
        services.AddScoped<IScheduledTransactionService, ScheduledTransactionService>();
        services.AddScoped<IBudgetService, BudgetService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IBackupService, BackupService>();
        services.AddScoped<IUserProfileService, UserProfileService>();
        services.AddScoped<ICurrencyService, CurrencyService>();
        services.AddScoped<IShoppingListService, ShoppingListService>();

        return services;
    }
}