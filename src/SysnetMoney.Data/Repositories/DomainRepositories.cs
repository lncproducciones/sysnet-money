using SysnetMoney.Data.IndexedDb;
using SysnetMoney.Entities.Accounts;
using SysnetMoney.Entities.Budgets;
using SysnetMoney.Entities.Categories;
using SysnetMoney.Entities.Payees;
using SysnetMoney.Entities.Scheduled;
using SysnetMoney.Entities.Transactions;

namespace SysnetMoney.Data.Repositories;

public interface IAccountRepository : Abstractions.IRepository<Account>
{
    Task<IReadOnlyList<Account>> GetActiveAsync(CancellationToken cancellationToken = default);
}

public sealed class AccountRepository : IndexedDbRepository<Account>, IAccountRepository
{
    public AccountRepository(IndexedDbClient db) : base(db, IndexedDbStoreNames.Accounts) { }

    public async Task<IReadOnlyList<Account>> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        var all = await GetAllAsync(cancellationToken);
        return all.Where(a => !a.IsArchived).OrderBy(a => a.SortOrder).ThenBy(a => a.Name).ToList();
    }
}

public interface ICategoryRepository : Abstractions.IRepository<Category>
{
    Task<IReadOnlyList<Category>> GetActiveAsync(CancellationToken cancellationToken = default);
}

public sealed class CategoryRepository : IndexedDbRepository<Category>, ICategoryRepository
{
    public CategoryRepository(IndexedDbClient db) : base(db, IndexedDbStoreNames.Categories) { }

    public async Task<IReadOnlyList<Category>> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        var all = await GetAllAsync(cancellationToken);
        return all.Where(c => !c.IsArchived).OrderBy(c => c.Name).ToList();
    }
}

public interface IPayeeRepository : Abstractions.IRepository<Payee>
{
    Task<IReadOnlyList<Payee>> GetActiveAsync(CancellationToken cancellationToken = default);
}

public sealed class PayeeRepository : IndexedDbRepository<Payee>, IPayeeRepository
{
    public PayeeRepository(IndexedDbClient db) : base(db, IndexedDbStoreNames.Payees) { }

    public async Task<IReadOnlyList<Payee>> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        var all = await GetAllAsync(cancellationToken);
        return all.Where(p => !p.IsArchived).OrderBy(p => p.Name).ToList();
    }
}

public interface ITransactionRepository : Abstractions.IRepository<Transaction>
{
    Task<IReadOnlyList<Transaction>> GetByAccountAsync(Guid accountId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Transaction>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);
}

public sealed class TransactionRepository : IndexedDbRepository<Transaction>, ITransactionRepository
{
    public TransactionRepository(IndexedDbClient db) : base(db, IndexedDbStoreNames.Transactions) { }

    public async Task<IReadOnlyList<Transaction>> GetByAccountAsync(Guid accountId, CancellationToken cancellationToken = default)
    {
        var all = await GetAllAsync(cancellationToken);
        return all
            .Where(t => !t.IsArchived && (t.AccountId == accountId || t.DestinationAccountId == accountId))
            .OrderByDescending(t => t.Date)
            .ThenByDescending(t => t.CreatedAtUtc)
            .ToList();
    }

    public async Task<IReadOnlyList<Transaction>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
        var start = fromDate.Date;
        var end = toDate.Date;
        var all = await GetAllAsync(cancellationToken);
        return all
            .Where(t => !t.IsArchived && t.Date.Date >= start && t.Date.Date <= end)
            .OrderByDescending(t => t.Date)
            .ThenByDescending(t => t.CreatedAtUtc)
            .ToList();
    }
}

public interface IScheduledTransactionRepository : Abstractions.IRepository<ScheduledTransaction>
{
    Task<IReadOnlyList<ScheduledTransaction>> GetDueAsync(DateTime asOfDate, CancellationToken cancellationToken = default);
}

public sealed class ScheduledTransactionRepository : IndexedDbRepository<ScheduledTransaction>, IScheduledTransactionRepository
{
    public ScheduledTransactionRepository(IndexedDbClient db) : base(db, IndexedDbStoreNames.ScheduledTransactions) { }

    public async Task<IReadOnlyList<ScheduledTransaction>> GetDueAsync(DateTime asOfDate, CancellationToken cancellationToken = default)
    {
        var target = asOfDate.Date;
        var all = await GetAllAsync(cancellationToken);
        return all
            .Where(s => !s.IsArchived && s.IsActive && s.NextRunDate.Date <= target && (!s.EndDate.HasValue || s.NextRunDate.Date <= s.EndDate.Value.Date))
            .OrderBy(s => s.NextRunDate)
            .ToList();
    }
}

public interface IBudgetRepository : Abstractions.IRepository<Budget>
{
    Task<IReadOnlyList<Budget>> GetByPeriodAsync(int year, int month, CancellationToken cancellationToken = default);
}

public sealed class BudgetRepository : IndexedDbRepository<Budget>, IBudgetRepository
{
    public BudgetRepository(IndexedDbClient db) : base(db, IndexedDbStoreNames.Budgets) { }

    public async Task<IReadOnlyList<Budget>> GetByPeriodAsync(int year, int month, CancellationToken cancellationToken = default)
    {
        var all = await GetAllAsync(cancellationToken);
        return all
            .Where(b => !b.IsArchived && b.Year == year && b.Month == month)
            .ToList();
    }
}