using Microsoft.Extensions.DependencyInjection;
using SysnetMoney.Data.Currencies;
using SysnetMoney.Data.IndexedDb;
using SysnetMoney.Data.Repositories;
using SysnetMoney.Data.UserProfile;

namespace SysnetMoney.Data;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSysnetMoneyData(this IServiceCollection services)
    {
        services.AddScoped<IndexedDbClient>();
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IPayeeRepository, PayeeRepository>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<IScheduledTransactionRepository, ScheduledTransactionRepository>();
        services.AddScoped<IBudgetRepository, BudgetRepository>();
        services.AddScoped<IUserProfileRepository, UserProfileRepository>();
        services.AddScoped<ICurrencyRepository, CurrencyRepository>();

        return services;
    }
}