using SysnetMoney.Data.Repositories;
using SysnetMoney.Entities.Enums;
using SysnetMoney.Entities.Transactions;
using SysnetMoney.Types.Transactions;

namespace SysnetMoney.Service.Transactions;

public sealed class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IPayeeRepository _payeeRepository;

    public TransactionService(
        ITransactionRepository transactionRepository,
        IAccountRepository accountRepository,
        ICategoryRepository categoryRepository,
        IPayeeRepository payeeRepository)
    {
        _transactionRepository = transactionRepository;
        _accountRepository = accountRepository;
        _categoryRepository = categoryRepository;
        _payeeRepository = payeeRepository;
    }

    public async Task<PagedTransactionsResultDto> GetPagedAsync(TransactionFilterDto filter, CancellationToken cancellationToken = default)
    {
        var transactions = (await _transactionRepository.GetAllAsync(cancellationToken))
            .Where(t => !t.IsArchived);

        if (filter.AccountId.HasValue)
        {
            transactions = transactions.Where(t =>
                t.AccountId == filter.AccountId.Value ||
                (t.Type == TransactionType.Transfer && t.DestinationAccountId == filter.AccountId.Value));
        }

        if (filter.CategoryId.HasValue)
        {
            transactions = transactions.Where(t => t.CategoryId == filter.CategoryId.Value);
        }

        if (filter.PayeeId.HasValue)
        {
            transactions = transactions.Where(t => t.PayeeId == filter.PayeeId.Value);
        }

        if (filter.Type.HasValue)
        {
            transactions = transactions.Where(t => t.Type == filter.Type.Value);
        }

        if (filter.FromDate.HasValue)
        {
            var from = filter.FromDate.Value.Date;
            transactions = transactions.Where(t => t.Date.Date >= from);
        }

        if (filter.ToDate.HasValue)
        {
            var to = filter.ToDate.Value.Date;
            transactions = transactions.Where(t => t.Date.Date <= to);
        }

        if (filter.OnlyUnreconciled == true)
        {
            transactions = transactions.Where(t => !t.IsReconciled);
        }

        var ordered = transactions
            .OrderByDescending(t => t.Date)
            .ThenByDescending(t => t.CreatedAtUtc)
            .ToList();

        var accounts = (await _accountRepository.GetAllAsync(cancellationToken)).ToDictionary(a => a.Id);
        var categories = (await _categoryRepository.GetAllAsync(cancellationToken)).ToDictionary(c => c.Id, c => c.Name);
        var payees = (await _payeeRepository.GetAllAsync(cancellationToken)).ToDictionary(p => p.Id, p => p.Name);

        var mapped = ordered.Select(t => MapToDto(t, accounts, categories, payees));

        if (!string.IsNullOrWhiteSpace(filter.SearchText))
        {
            var query = filter.SearchText.Trim();
            mapped = mapped.Where(dto =>
                dto.Description.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                (!string.IsNullOrWhiteSpace(dto.Reference) && dto.Reference.Contains(query, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrWhiteSpace(dto.PayeeName) && dto.PayeeName.Contains(query, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrWhiteSpace(dto.CategoryName) && dto.CategoryName.Contains(query, StringComparison.OrdinalIgnoreCase)) ||
                dto.AccountName.Contains(query, StringComparison.OrdinalIgnoreCase));
        }

        var filteredList = mapped.ToList();
        var totalIncome = filteredList.Where(x => x.Type == TransactionType.Income).Sum(x => x.Amount);
        var totalExpense = filteredList.Where(x => x.Type == TransactionType.Expense).Sum(x => x.Amount);

        var page = Math.Max(1, filter.Page);
        var pageSize = Math.Clamp(filter.PageSize, 1, 200);
        var pagedItems = filteredList
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new PagedTransactionsResultDto(
            Items: pagedItems,
            TotalCount: filteredList.Count,
            Page: page,
            PageSize: pageSize,
            TotalIncome: totalIncome,
            TotalExpense: totalExpense
        );
    }

    public async Task<TransactionDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var tx = await _transactionRepository.GetByIdAsync(id, cancellationToken);
        if (tx is null || tx.IsArchived)
        {
            return null;
        }

        var accounts = (await _accountRepository.GetAllAsync(cancellationToken)).ToDictionary(a => a.Id);
        var categories = (await _categoryRepository.GetAllAsync(cancellationToken)).ToDictionary(c => c.Id, c => c.Name);
        var payees = (await _payeeRepository.GetAllAsync(cancellationToken)).ToDictionary(p => p.Id, p => p.Name);

        return MapToDto(tx, accounts, categories, payees);
    }

    public async Task<TransactionDto> CreateAsync(CreateTransactionRequest request, CancellationToken cancellationToken = default)
    {
        await ValidateTransactionAsync(request.AccountId, request.DestinationAccountId, request.Type, request.Amount, cancellationToken);

        var entity = new Transaction
        {
            AccountId = request.AccountId,
            DestinationAccountId = request.Type == TransactionType.Transfer ? request.DestinationAccountId : null,
            CategoryId = request.Type == TransactionType.Transfer ? null : request.CategoryId,
            PayeeId = request.PayeeId,
            Type = request.Type,
            Amount = request.Amount,
            Date = request.Date.Date,
            Description = request.Description.Trim(),
            Reference = request.Reference?.Trim(),
            IsReconciled = request.IsReconciled
        };

        await _transactionRepository.UpsertAsync(entity, cancellationToken);
        return (await GetByIdAsync(entity.Id, cancellationToken))!;
    }

    public async Task<TransactionDto> UpdateAsync(UpdateTransactionRequest request, CancellationToken cancellationToken = default)
    {
        await ValidateTransactionAsync(request.AccountId, request.DestinationAccountId, request.Type, request.Amount, cancellationToken);

        var entity = await _transactionRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"No se encontró el movimiento con Id {request.Id}.");

        entity.AccountId = request.AccountId;
        entity.DestinationAccountId = request.Type == TransactionType.Transfer ? request.DestinationAccountId : null;
        entity.CategoryId = request.Type == TransactionType.Transfer ? null : request.CategoryId;
        entity.PayeeId = request.PayeeId;
        entity.Type = request.Type;
        entity.Amount = request.Amount;
        entity.Date = request.Date.Date;
        entity.Description = request.Description.Trim();
        entity.Reference = request.Reference?.Trim();
        entity.IsReconciled = request.IsReconciled;

        await _transactionRepository.UpsertAsync(entity, cancellationToken);
        return (await GetByIdAsync(entity.Id, cancellationToken))!;
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        => _transactionRepository.DeleteAsync(id, cancellationToken);

    private async Task ValidateTransactionAsync(
        Guid accountId,
        Guid? destinationAccountId,
        TransactionType type,
        decimal amount,
        CancellationToken cancellationToken)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("El monto del movimiento debe ser mayor que cero.", nameof(amount));
        }

        var sourceAccount = await _accountRepository.GetByIdAsync(accountId, cancellationToken)
            ?? throw new KeyNotFoundException("La cuenta de origen no existe.");

        if (type == TransactionType.Transfer)
        {
            if (!destinationAccountId.HasValue || destinationAccountId.Value == Guid.Empty)
            {
                throw new ArgumentException("Debe seleccionar una cuenta de destino para una transferencia.", nameof(destinationAccountId));
            }

            if (destinationAccountId.Value == accountId)
            {
                throw new InvalidOperationException("La cuenta de origen y la cuenta de destino no pueden ser la misma.");
            }

            var destAccount = await _accountRepository.GetByIdAsync(destinationAccountId.Value, cancellationToken)
                ?? throw new KeyNotFoundException("La cuenta de destino no existe.");

            if (!string.Equals(sourceAccount.CurrencyCode, destAccount.CurrencyCode, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Por ahora las transferencias directas requieren cuentas con la misma moneda.");
            }
        }
    }

    private static TransactionDto MapToDto(
        Transaction tx,
        IReadOnlyDictionary<Guid, Entities.Accounts.Account> accounts,
        IReadOnlyDictionary<Guid, string> categories,
        IReadOnlyDictionary<Guid, string> payees)
    {
        accounts.TryGetValue(tx.AccountId, out var sourceAccount);
        string? destName = null;
        if (tx.DestinationAccountId.HasValue && accounts.TryGetValue(tx.DestinationAccountId.Value, out var destAccount))
        {
            destName = destAccount.Name;
        }

        return new TransactionDto(
            Id: tx.Id,
            AccountId: tx.AccountId,
            AccountName: sourceAccount?.Name ?? "Cuenta desconocida",
            CurrencyCode: sourceAccount?.CurrencyCode ?? "USD",
            DestinationAccountId: tx.DestinationAccountId,
            DestinationAccountName: destName,
            CategoryId: tx.CategoryId,
            CategoryName: tx.CategoryId.HasValue && categories.TryGetValue(tx.CategoryId.Value, out var catName) ? catName : null,
            PayeeId: tx.PayeeId,
            PayeeName: tx.PayeeId.HasValue && payees.TryGetValue(tx.PayeeId.Value, out var payeeName) ? payeeName : null,
            Type: tx.Type,
            Amount: tx.Amount,
            Date: tx.Date,
            Description: tx.Description,
            Reference: tx.Reference,
            IsReconciled: tx.IsReconciled,
            ScheduledTransactionId: tx.ScheduledTransactionId,
            UpdatedAtUtc: tx.UpdatedAtUtc
        );
    }
}