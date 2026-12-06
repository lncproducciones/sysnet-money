using SysnetMoney.Data.Repositories;
using SysnetMoney.Entities.Payees;
using SysnetMoney.Types.Payees;

namespace SysnetMoney.Service.Payees;

public sealed class PayeeService : IPayeeService
{
    private readonly IPayeeRepository _payeeRepository;
    private readonly ICategoryRepository _categoryRepository;

    public PayeeService(IPayeeRepository payeeRepository, ICategoryRepository categoryRepository)
    {
        _payeeRepository = payeeRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<IReadOnlyList<PayeeDto>> GetAllAsync(bool includeArchived = false, CancellationToken cancellationToken = default)
    {
        var payees = await _payeeRepository.GetAllAsync(cancellationToken);
        var categories = await _categoryRepository.GetAllAsync(cancellationToken);
        var categoryMap = categories.ToDictionary(c => c.Id, c => c.Name);

        var filtered = includeArchived
            ? payees
            : payees.Where(p => !p.IsArchived);

        return filtered
            .OrderBy(p => p.Name)
            .Select(p => new PayeeDto(
                Id: p.Id,
                Name: p.Name,
                DefaultCategoryId: p.DefaultCategoryId,
                DefaultCategoryName: p.DefaultCategoryId.HasValue && categoryMap.TryGetValue(p.DefaultCategoryId.Value, out var name)
                    ? name
                    : null,
                Notes: p.Notes,
                IsArchived: p.IsArchived
            ))
            .ToList();
    }

    public async Task<PayeeDto> CreateAsync(CreatePayeeRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ArgumentException("El nombre del beneficiario es obligatorio.", nameof(request));
        }

        var entity = new Payee
        {
            Name = request.Name.Trim(),
            DefaultCategoryId = request.DefaultCategoryId,
            Notes = request.Notes?.Trim()
        };

        await _payeeRepository.UpsertAsync(entity, cancellationToken);
        var all = await GetAllAsync(includeArchived: true, cancellationToken);
        return all.First(p => p.Id == entity.Id);
    }

    public async Task<PayeeDto> UpdateAsync(UpdatePayeeRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ArgumentException("El nombre del beneficiario es obligatorio.", nameof(request));
        }

        var entity = await _payeeRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"No se encontró el beneficiario con Id {request.Id}.");

        entity.Name = request.Name.Trim();
        entity.DefaultCategoryId = request.DefaultCategoryId;
        entity.Notes = request.Notes?.Trim();
        entity.IsArchived = request.IsArchived;

        await _payeeRepository.UpsertAsync(entity, cancellationToken);
        var all = await GetAllAsync(includeArchived: true, cancellationToken);
        return all.First(p => p.Id == entity.Id);
    }

    public async Task ArchiveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _payeeRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"No se encontró el beneficiario con Id {id}.");

        entity.IsArchived = true;
        await _payeeRepository.UpsertAsync(entity, cancellationToken);
    }
}