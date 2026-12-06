using SysnetMoney.Data.Repositories;
using SysnetMoney.Entities.Categories;
using SysnetMoney.Types.Categories;

namespace SysnetMoney.Service.Categories;

public sealed class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(bool includeArchived = false, CancellationToken cancellationToken = default)
    {
        var categories = await _categoryRepository.GetAllAsync(cancellationToken);
        var byId = categories.ToDictionary(c => c.Id);

        var filtered = includeArchived
            ? categories
            : categories.Where(c => !c.IsArchived);

        return filtered
            .OrderBy(c => c.Name)
            .Select(c =>
            {
                string? parentName = null;
                if (c.ParentCategoryId.HasValue && byId.TryGetValue(c.ParentCategoryId.Value, out var parent))
                {
                    parentName = parent.Name;
                }

                return new CategoryDto(
                    Id: c.Id,
                    Name: c.Name,
                    Kind: c.Kind,
                    ParentCategoryId: c.ParentCategoryId,
                    ParentCategoryName: parentName,
                    ColorHex: c.ColorHex,
                    Icon: c.Icon,
                    IsArchived: c.IsArchived
                );
            })
            .ToList();
    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ArgumentException("El nombre de la categoría es obligatorio.", nameof(request));
        }

        var entity = new Category
        {
            Name = request.Name.Trim(),
            Kind = request.Kind,
            ParentCategoryId = request.ParentCategoryId,
            ColorHex = request.ColorHex?.Trim(),
            Icon = request.Icon?.Trim()
        };

        await _categoryRepository.UpsertAsync(entity, cancellationToken);
        var all = await GetAllAsync(includeArchived: true, cancellationToken);
        return all.First(c => c.Id == entity.Id);
    }

    public async Task<CategoryDto> UpdateAsync(UpdateCategoryRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ArgumentException("El nombre de la categoría es obligatorio.", nameof(request));
        }

        if (request.ParentCategoryId == request.Id)
        {
            throw new InvalidOperationException("Una categoría no puede ser su propia categoría padre.");
        }

        var entity = await _categoryRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"No se encontró la categoría con Id {request.Id}.");

        entity.Name = request.Name.Trim();
        entity.Kind = request.Kind;
        entity.ParentCategoryId = request.ParentCategoryId;
        entity.ColorHex = request.ColorHex?.Trim();
        entity.Icon = request.Icon?.Trim();
        entity.IsArchived = request.IsArchived;

        await _categoryRepository.UpsertAsync(entity, cancellationToken);
        var all = await GetAllAsync(includeArchived: true, cancellationToken);
        return all.First(c => c.Id == entity.Id);
    }

    public async Task ArchiveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _categoryRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"No se encontró la categoría con Id {id}.");

        entity.IsArchived = true;
        await _categoryRepository.UpsertAsync(entity, cancellationToken);
    }
}