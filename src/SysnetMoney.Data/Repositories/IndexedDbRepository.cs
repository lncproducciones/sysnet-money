using SysnetMoney.Data.Abstractions;
using SysnetMoney.Data.IndexedDb;
using SysnetMoney.Entities.Common;

namespace SysnetMoney.Data.Repositories;

public class IndexedDbRepository<T> : IRepository<T> where T : AuditableEntity
{
    private readonly IndexedDbClient _db;
    private readonly string _storeName;

    protected IndexedDbClient Db => _db;
    protected string StoreName => _storeName;

    public IndexedDbRepository(IndexedDbClient db, string storeName)
    {
        _db = db;
        _storeName = storeName;
    }

    public Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default)
        => _db.GetAllAsync<T>(_storeName, cancellationToken);

    public Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.GetByIdAsync<T>(_storeName, id, cancellationToken);

    public Task UpsertAsync(T entity, CancellationToken cancellationToken = default)
    {
        entity.Touch();
        return _db.UpsertAsync(_storeName, entity, cancellationToken);
    }

    public Task UpsertManyAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
    {
        var list = entities.ToList();
        foreach (var entity in list)
        {
            entity.Touch();
        }
        return _db.UpsertManyAsync(_storeName, list, cancellationToken);
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.DeleteAsync(_storeName, id, cancellationToken);

    public Task ClearAsync(CancellationToken cancellationToken = default)
        => _db.ClearAsync(_storeName, cancellationToken);
}