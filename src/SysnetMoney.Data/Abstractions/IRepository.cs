using SysnetMoney.Entities.Common;

namespace SysnetMoney.Data.Abstractions;

public interface IRepository<T> where T : AuditableEntity
{
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task UpsertAsync(T entity, CancellationToken cancellationToken = default);
    Task UpsertManyAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task ClearAsync(CancellationToken cancellationToken = default);
}