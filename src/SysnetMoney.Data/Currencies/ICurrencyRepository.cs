using SysnetMoney.Data.IndexedDb;
using SysnetMoney.Entities.Currencies;

namespace SysnetMoney.Data.Currencies;

public interface ICurrencyRepository
{
    Task<IReadOnlyList<Currency>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Currency?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task UpsertAsync(Currency currency, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

public sealed class CurrencyRepository(IndexedDbClient db) : ICurrencyRepository
{
    private const string StoreName = IndexedDbStoreNames.Currencies;

    public Task<IReadOnlyList<Currency>> GetAllAsync(CancellationToken cancellationToken = default)
        => db.GetAllAsync<Currency>(StoreName, cancellationToken);

    public Task<Currency?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => db.GetByIdAsync<Currency>(StoreName, id, cancellationToken);

    public Task UpsertAsync(Currency currency, CancellationToken cancellationToken = default)
        => db.UpsertAsync(StoreName, currency, cancellationToken);

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        => db.DeleteAsync(StoreName, id, cancellationToken);
}