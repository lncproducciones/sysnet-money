using SysnetMoney.Data.Currencies;
using SysnetMoney.Entities.Currencies;
using SysnetMoney.Types.Currencies;

namespace SysnetMoney.Service.Currencies;

public interface ICurrencyService
{
    Task<IReadOnlyList<CurrencyDto>> GetAllAsync(bool includeArchived = false, CancellationToken cancellationToken = default);
    Task<CurrencyDto> CreateAsync(CreateCurrencyRequest request, CancellationToken cancellationToken = default);
    Task<CurrencyDto> UpdateAsync(UpdateCurrencyRequest request, CancellationToken cancellationToken = default);
    Task ArchiveAsync(Guid id, CancellationToken cancellationToken = default);
}

public sealed class CurrencyService(ICurrencyRepository repository) : ICurrencyService
{
    public async Task<IReadOnlyList<CurrencyDto>> GetAllAsync(bool includeArchived = false, CancellationToken cancellationToken = default)
    {
        var items = (await repository.GetAllAsync(cancellationToken)).ToList();

        if (items.Count == 0 && !includeArchived)
        {
            var now = DateTime.UtcNow;
            var usd = new Currency
            {
                Id = Guid.NewGuid(),
                Code = "USD",
                Name = "US Dollar",
                Symbol = "$",
                RateToUsd = 1m,
                IsDefault = true,
                IsArchived = false,
                CreatedAtUtc = now,
                UpdatedAtUtc = now
            };
            await repository.UpsertAsync(usd, cancellationToken);
            items.Add(usd);
        }

        return items
            .Where(c => includeArchived || !c.IsArchived)
            .OrderByDescending(c => c.IsDefault)
            .ThenBy(c => c.Code)
            .Select(MapToDto)
            .ToList();
    }

    public async Task<CurrencyDto> CreateAsync(CreateCurrencyRequest request, CancellationToken cancellationToken = default)
    {
        Validate(request.Code, request.Name, request.Symbol, request.RateToUsd);

        var code = request.Code.Trim().ToUpperInvariant();
        var existing = await repository.GetAllAsync(cancellationToken);
        if (existing.Any(c => !c.IsArchived && string.Equals(c.Code, code, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException($"Ya existe una moneda activa con el código '{code}'.");

        if (request.IsDefault)
            await ClearDefaultAsync(existing, cancellationToken);

        var now = DateTime.UtcNow;
        var entity = new Currency
        {
            Id = Guid.NewGuid(),
            Code = code,
            Name = request.Name.Trim(),
            Symbol = request.Symbol.Trim(),
            RateToUsd = code == "USD" ? 1m : request.RateToUsd,
            IsDefault = request.IsDefault,
            IsArchived = false,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        await repository.UpsertAsync(entity, cancellationToken);
        return MapToDto(entity);
    }

    public async Task<CurrencyDto> UpdateAsync(UpdateCurrencyRequest request, CancellationToken cancellationToken = default)
    {
        Validate(request.Code, request.Name, request.Symbol, request.RateToUsd);

        var entity = await repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException("No se encontró la moneda solicitada.");

        var code = request.Code.Trim().ToUpperInvariant();
        var all = await repository.GetAllAsync(cancellationToken);

        if (request.IsDefault)
            await ClearDefaultAsync(all.Where(x => x.Id != entity.Id), cancellationToken);

        entity.Code = code;
        entity.Name = request.Name.Trim();
        entity.Symbol = request.Symbol.Trim();
        entity.RateToUsd = code == "USD" ? 1m : request.RateToUsd;
        entity.IsDefault = request.IsDefault;
        entity.IsArchived = request.IsArchived;
        entity.UpdatedAtUtc = DateTime.UtcNow;

        await repository.UpsertAsync(entity, cancellationToken);
        return MapToDto(entity);
    }

    public async Task ArchiveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException("No se encontró la moneda.");

        entity.IsArchived = true;
        entity.IsDefault = false;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        await repository.UpsertAsync(entity, cancellationToken);
    }

    private async Task ClearDefaultAsync(IEnumerable<Currency> currencies, CancellationToken cancellationToken)
    {
        foreach (var item in currencies.Where(c => c.IsDefault))
        {
            item.IsDefault = false;
            item.UpdatedAtUtc = DateTime.UtcNow;
            await repository.UpsertAsync(item, cancellationToken);
        }
    }

    private static void Validate(string code, string name, string symbol, decimal rateToUsd)
    {
        if (string.IsNullOrWhiteSpace(code) || code.Trim().Length > 6)
            throw new ArgumentException("El código de moneda es obligatorio (máx. 6 caracteres).", nameof(code));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("El nombre de la moneda es obligatorio.", nameof(name));
        if (string.IsNullOrWhiteSpace(symbol))
            throw new ArgumentException("El símbolo de la moneda es obligatorio.", nameof(symbol));
        if (rateToUsd <= 0m)
            throw new ArgumentException("La tasa de cambio contra el USD debe ser mayor que cero.", nameof(rateToUsd));
    }

    private static CurrencyDto MapToDto(Currency c) => new(
        c.Id, c.Code, c.Name, c.Symbol, c.RateToUsd, c.IsDefault, c.IsArchived
    );
}