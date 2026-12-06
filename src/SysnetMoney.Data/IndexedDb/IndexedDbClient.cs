using System.Text.Json;
using Microsoft.JSInterop;

namespace SysnetMoney.Data.IndexedDb;

public sealed class IndexedDbClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly IJSRuntime _jsRuntime;

    public IndexedDbClient(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public Task EnsureInitializedAsync(CancellationToken cancellationToken = default)
        => _jsRuntime.InvokeVoidAsync("sysnetDb.open", cancellationToken).AsTask();

    public async Task<IReadOnlyList<T>> GetAllAsync<T>(string storeName, CancellationToken cancellationToken = default)
    {
        var items = await _jsRuntime.InvokeAsync<List<T>>("sysnetDb.getAll", cancellationToken, storeName);
        return items;
    }

    public Task<T?> GetByIdAsync<T>(string storeName, Guid id, CancellationToken cancellationToken = default)
        => _jsRuntime.InvokeAsync<T?>("sysnetDb.getById", cancellationToken, storeName, id.ToString()).AsTask();

    public async Task UpsertAsync<T>(string storeName, T item, CancellationToken cancellationToken = default)
    {
        var jsonElement = JsonSerializer.SerializeToElement(item, JsonOptions);
        await _jsRuntime.InvokeVoidAsync("sysnetDb.upsert", cancellationToken, storeName, jsonElement);
    }

    public async Task UpsertManyAsync<T>(string storeName, IEnumerable<T> items, CancellationToken cancellationToken = default)
    {
        var list = items.ToList();
        if (list.Count == 0)
        {
            return;
        }

        var jsonElement = JsonSerializer.SerializeToElement(list, JsonOptions);
        await _jsRuntime.InvokeVoidAsync("sysnetDb.upsertMany", cancellationToken, storeName, jsonElement);
    }

    public Task DeleteAsync(string storeName, Guid id, CancellationToken cancellationToken = default)
        => _jsRuntime.InvokeVoidAsync("sysnetDb.deleteById", cancellationToken, storeName, id.ToString()).AsTask();

    public Task ClearAsync(string storeName, CancellationToken cancellationToken = default)
        => _jsRuntime.InvokeVoidAsync("sysnetDb.clearStore", cancellationToken, storeName).AsTask();
}