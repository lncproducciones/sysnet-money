using SysnetMoney.Data.Repositories;
using SysnetMoney.Entities.Enums;
using SysnetMoney.Entities.Scheduled;
using SysnetMoney.Entities.Transactions;
using SysnetMoney.Types.Scheduled;

namespace SysnetMoney.Service.Scheduled;

public sealed class ScheduledTransactionService : IScheduledTransactionService
{
    private readonly IScheduledTransactionRepository _scheduledRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IPayeeRepository _payeeRepository;

    public ScheduledTransactionService(
        IScheduledTransactionRepository scheduledRepository,
        ITransactionRepository transactionRepository,
        IAccountRepository accountRepository,
        ICategoryRepository categoryRepository,
        IPayeeRepository payeeRepository)
    {
        _scheduledRepository = scheduledRepository;
        _transactionRepository = transactionRepository;
        _accountRepository = accountRepository;
        _categoryRepository = categoryRepository;
        _payeeRepository = payeeRepository;
    }

    public async Task<IReadOnlyList<ScheduledTransactionDto>> GetAllAsync(bool includeArchived = false, CancellationToken cancellationToken = default)
    {
        var items = await _scheduledRepository.GetAllAsync(cancellationToken);
        var accounts = (await _accountRepository.GetAllAsync(cancellationToken)).ToDictionary(a => a.Id);
        var categories = (await _categoryRepository.GetAllAsync(cancellationToken)).ToDictionary(c => c.Id, c => c.Name);
        var payees = (await _payeeRepository.GetAllAsync(cancellationToken)).ToDictionary(p => p.Id, p => p.Name);

        var filtered = includeArchived
            ? items
            : items.Where(i => !i.IsArchived);

        return filtered
            .OrderBy(i => i.NextRunDate)
            .ThenBy(i => i.Description)
            .Select(i => MapToDto(i, accounts, categories, payees))
            .ToList();
    }

    public async Task<ScheduledTransactionDto> CreateAsync(CreateScheduledTransactionRequest request, CancellationToken cancellationToken = default)
    {
        ValidateRequest(request.Amount, request.Interval, request.StartDate, request.EndDate);

        var entity = new ScheduledTransaction
        {
            AccountId = request.AccountId,
            DestinationAccountId = request.Type == TransactionType.Transfer ? request.DestinationAccountId : null,
            CategoryId = request.Type == TransactionType.Transfer ? null : request.CategoryId,
            PayeeId = request.PayeeId,
            Type = request.Type,
            Amount = request.Amount,
            Description = request.Description.Trim(),
            Frequency = request.Frequency,
            Interval = Math.Max(1, request.Interval),
            StartDate = request.StartDate.Date,
            NextRunDate = request.StartDate.Date,
            EndDate = request.EndDate?.Date,
            IsActive = request.IsActive,
            AutoPost = request.AutoPost
        };

        await _scheduledRepository.UpsertAsync(entity, cancellationToken);
        var all = await GetAllAsync(includeArchived: true, cancellationToken);
        return all.First(x => x.Id == entity.Id);
    }

    public async Task<ScheduledTransactionDto> UpdateAsync(UpdateScheduledTransactionRequest request, CancellationToken cancellationToken = default)
    {
        ValidateRequest(request.Amount, request.Interval, request.StartDate, request.EndDate);

        var entity = await _scheduledRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"No se encontró el movimiento programado con Id {request.Id}.");

        entity.AccountId = request.AccountId;
        entity.DestinationAccountId = request.Type == TransactionType.Transfer ? request.DestinationAccountId : null;
        entity.CategoryId = request.Type == TransactionType.Transfer ? null : request.CategoryId;
        entity.PayeeId = request.PayeeId;
        entity.Type = request.Type;
        entity.Amount = request.Amount;
        entity.Description = request.Description.Trim();
        entity.Frequency = request.Frequency;
        entity.Interval = Math.Max(1, request.Interval);
        entity.StartDate = request.StartDate.Date;
        entity.NextRunDate = request.NextRunDate.Date;
        entity.EndDate = request.EndDate?.Date;
        entity.IsActive = request.IsActive;
        entity.AutoPost = request.AutoPost;

        await _scheduledRepository.UpsertAsync(entity, cancellationToken);
        var all = await GetAllAsync(includeArchived: true, cancellationToken);
        return all.First(x => x.Id == entity.Id);
    }

    public async Task ArchiveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _scheduledRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"No se encontró el movimiento programado con Id {id}.");

        entity.IsArchived = true;
        entity.IsActive = false;
        await _scheduledRepository.UpsertAsync(entity, cancellationToken);
    }

    public async Task<int> ProcessDueAsync(DateTime? asOfDate = null, CancellationToken cancellationToken = default)
    {
        var targetDate = (asOfDate ?? DateTime.Today).Date;
        var dueItems = await _scheduledRepository.GetDueAsync(targetDate, cancellationToken);
        var postedCount = 0;

        foreach (var item in dueItems)
        {
            if (!item.AutoPost)
            {
                continue;
            }

            while (item.IsActive && !item.IsArchived && item.NextRunDate.Date <= targetDate &&
                   (!item.EndDate.HasValue || item.NextRunDate.Date <= item.EndDate.Value.Date))
            {
                var tx = new Transaction
                {
                    AccountId = item.AccountId,
                    DestinationAccountId = item.DestinationAccountId,
                    CategoryId = item.CategoryId,
                    PayeeId = item.PayeeId,
                    Type = item.Type,
                    Amount = item.Amount,
                    Date = item.NextRunDate.Date,
                    Description = item.Description,
                    ScheduledTransactionId = item.Id
                };

                await _transactionRepository.UpsertAsync(tx, cancellationToken);
                postedCount++;

                if (item.Frequency == RecurrenceFrequency.Once)
                {
                    item.IsActive = false;
                    break;
                }

                var nextDate = CalculateNextDate(item.NextRunDate.Date, item.Frequency, item.Interval);
                if (item.EndDate.HasValue && nextDate > item.EndDate.Value.Date)
                {
                    item.IsActive = false;
                    break;
                }

                item.NextRunDate = nextDate;
            }

            await _scheduledRepository.UpsertAsync(item, cancellationToken);
        }

        return postedCount;
    }

    public static DateTime CalculateNextDate(DateTime currentDate, RecurrenceFrequency frequency, int interval)
    {
        var step = Math.Max(1, interval);
        return frequency switch
        {
            RecurrenceFrequency.Daily => currentDate.AddDays(step),
            RecurrenceFrequency.Weekly => currentDate.AddDays(7 * step),
            RecurrenceFrequency.Biweekly => currentDate.AddDays(14 * step),
            RecurrenceFrequency.Monthly => currentDate.AddMonths(step),
            RecurrenceFrequency.Quarterly => currentDate.AddMonths(3 * step),
            RecurrenceFrequency.Yearly => currentDate.AddYears(step),
            _ => currentDate
        };
    }

    private static void ValidateRequest(decimal amount, int interval, DateTime startDate, DateTime? endDate)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("El monto debe ser mayor que cero.", nameof(amount));
        }

        if (interval <= 0)
        {
            throw new ArgumentException("El intervalo de recurrencia debe ser al menos 1.", nameof(interval));
        }

        if (endDate.HasValue && endDate.Value.Date < startDate.Date)
        {
            throw new ArgumentException("La fecha de fin no puede ser anterior a la fecha de inicio.", nameof(endDate));
        }
    }

    private static ScheduledTransactionDto MapToDto(
        ScheduledTransaction item,
        IReadOnlyDictionary<Guid, Entities.Accounts.Account> accounts,
        IReadOnlyDictionary<Guid, string> categories,
        IReadOnlyDictionary<Guid, string> payees)
    {
        accounts.TryGetValue(item.AccountId, out var sourceAccount);
        string? destName = null;
        if (item.DestinationAccountId.HasValue && accounts.TryGetValue(item.DestinationAccountId.Value, out var destAccount))
        {
            destName = destAccount.Name;
        }

        return new ScheduledTransactionDto(
            Id: item.Id,
            AccountId: item.AccountId,
            AccountName: sourceAccount?.Name ?? "Cuenta desconocida",
            CurrencyCode: sourceAccount?.CurrencyCode ?? "USD",
            DestinationAccountId: item.DestinationAccountId,
            DestinationAccountName: destName,
            CategoryId: item.CategoryId,
            CategoryName: item.CategoryId.HasValue && categories.TryGetValue(item.CategoryId.Value, out var catName) ? catName : null,
            PayeeId: item.PayeeId,
            PayeeName: item.PayeeId.HasValue && payees.TryGetValue(item.PayeeId.Value, out var payeeName) ? payeeName : null,
            Type: item.Type,
            Amount: item.Amount,
            Description: item.Description,
            Frequency: item.Frequency,
            Interval: item.Interval,
            StartDate: item.StartDate,
            NextRunDate: item.NextRunDate,
            EndDate: item.EndDate,
            IsActive: item.IsActive,
            AutoPost: item.AutoPost
        );
    }
}