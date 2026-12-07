using System.Text.Json;
using Microsoft.JSInterop;
using SysnetMoney.Entities.Enums;
using SysnetMoney.Service.Accounts;
using SysnetMoney.Service.Categories;
using SysnetMoney.Service.Payees;
using SysnetMoney.Service.Transactions;
using SysnetMoney.Types.Categories;
using SysnetMoney.Types.Payees;
using SysnetMoney.Types.Shopping;
using SysnetMoney.Types.Transactions;

namespace SysnetMoney.Service.Shopping;

public sealed class ShoppingListService : IShoppingListService
{
    private const string StoreName = "shoppingItems";

    private readonly IJSRuntime _jsRuntime;
    private readonly IPayeeService _payeeService;
    private readonly ICategoryService _categoryService;
    private readonly ITransactionService _transactionService;
    private readonly IAccountService _accountService;

    public ShoppingListService(
        IJSRuntime jsRuntime,
        IPayeeService payeeService,
        ICategoryService categoryService,
        ITransactionService transactionService,
        IAccountService accountService)
    {
        _jsRuntime = jsRuntime;
        _payeeService = payeeService;
        _categoryService = categoryService;
        _transactionService = transactionService;
        _accountService = accountService;
    }

    public async Task<IReadOnlyList<ShoppingListItemDto>> GetAllAsync()
    {
        var rawItems = await _jsRuntime.InvokeAsync<List<ShoppingItemRecord>>("sysnetDb.getAll", StoreName)
                       ?? new List<ShoppingItemRecord>();

        return rawItems
            .Select(MapToDto)
            .OrderBy(i => i.IsChecked)
            .ThenBy(i => i.SortOrder)
            .ThenBy(i => i.CreatedAt)
            .ToList();
    }

    public async Task<ShoppingListItemDto> AddItemAsync(CreateShoppingItemRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ArgumentException("El nombre del producto es obligatorio.", nameof(request.Name));
        }

        var existing = await GetAllAsync();
        var nextOrder = existing.Count == 0 ? 1 : existing.Max(x => x.SortOrder) + 1;
        var now = DateTime.UtcNow;

        var record = new ShoppingItemRecord
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim(),
            IsChecked = false,
            Quantity = request.Quantity > 0m ? request.Quantity : 1m,
            UnitPrice = request.UnitPrice >= 0m ? request.UnitPrice : 0m,
            CurrencyCode = string.IsNullOrWhiteSpace(request.CurrencyCode) ? "USD" : request.CurrencyCode.Trim().ToUpperInvariant(),
            SortOrder = nextOrder,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _jsRuntime.InvokeVoidAsync("sysnetDb.put", StoreName, record);
        return MapToDto(record);
    }

    public async Task<ShoppingListItemDto> UpdateItemAsync(UpdateShoppingItemRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ArgumentException("El nombre del producto es obligatorio.", nameof(request.Name));
        }

        var current = await GetRecordByIdAsync(request.Id)
                      ?? throw new InvalidOperationException("No se encontró el producto en la lista de mercado.");

        var updated = current with
        {
            Name = request.Name.Trim(),
            Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim(),
            IsChecked = request.IsChecked,
            Quantity = request.Quantity > 0m ? request.Quantity : 1m,
            UnitPrice = request.UnitPrice >= 0m ? request.UnitPrice : 0m,
            CurrencyCode = string.IsNullOrWhiteSpace(request.CurrencyCode) ? current.CurrencyCode : request.CurrencyCode.Trim().ToUpperInvariant(),
            UpdatedAt = DateTime.UtcNow
        };

        await _jsRuntime.InvokeVoidAsync("sysnetDb.put", StoreName, updated);
        return MapToDto(updated);
    }

    public async Task<ShoppingListItemDto> SelectItemAsync(SelectShoppingItemRequest request)
    {
        if (request.Quantity <= 0m)
        {
            throw new ArgumentException("La cantidad debe ser mayor que cero.", nameof(request.Quantity));
        }

        if (request.UnitPrice < 0m)
        {
            throw new ArgumentException("El precio unitario no puede ser negativo.", nameof(request.UnitPrice));
        }

        var current = await GetRecordByIdAsync(request.Id)
                      ?? throw new InvalidOperationException("No se encontró el producto en la lista de mercado.");

        var updated = current with
        {
            IsChecked = true,
            Quantity = request.Quantity,
            UnitPrice = request.UnitPrice,
            CurrencyCode = string.IsNullOrWhiteSpace(request.CurrencyCode) ? current.CurrencyCode : request.CurrencyCode.Trim().ToUpperInvariant(),
            UpdatedAt = DateTime.UtcNow
        };

        await _jsRuntime.InvokeVoidAsync("sysnetDb.put", StoreName, updated);
        return MapToDto(updated);
    }

    public async Task<ShoppingListItemDto> UncheckItemAsync(Guid id)
    {
        var current = await GetRecordByIdAsync(id)
                      ?? throw new InvalidOperationException("No se encontró el producto en la lista de mercado.");

        var updated = current with
        {
            IsChecked = false,
            UpdatedAt = DateTime.UtcNow
        };

        await _jsRuntime.InvokeVoidAsync("sysnetDb.put", StoreName, updated);
        return MapToDto(updated);
    }

    public async Task DeleteItemAsync(Guid id)
    {
        await _jsRuntime.InvokeVoidAsync("sysnetDb.delete", StoreName, id);
    }

    public async Task<ShoppingCheckoutResultDto> CheckoutAsync(CheckoutShoppingListRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.StoreName))
        {
            throw new ArgumentException("Debes indicar el nombre de la tienda o comercio.", nameof(request.StoreName));
        }

        if (request.Payments is null || request.Payments.Count == 0)
        {
            throw new ArgumentException("Debes seleccionar al menos una cuenta para realizar el pago.", nameof(request.Payments));
        }

        var validPayments = request.Payments.Where(p => p.AccountId != Guid.Empty && p.Amount > 0m).ToList();
        if (validPayments.Count == 0)
        {
            throw new InvalidOperationException("El monto a pagar debe ser mayor que cero en al menos una cuenta.");
        }

        var allItems = (await GetAllAsync()).ToList();
        var checkedItems = allItems.Where(i => i.IsChecked).ToList();
        if (checkedItems.Count == 0)
        {
            throw new InvalidOperationException("Selecciona al menos un producto con su cantidad y precio antes de pagar.");
        }

        var payee = await ResolveOrCreateStorePayeeAsync(request.StoreName.Trim());
        var category = await ResolveOrCreateMercadoCategoryAsync();
        var accounts = (await _accountService.GetAllAsync()).ToDictionary(a => a.Id);

        var itemsSummary = string.Join(", ", checkedItems.Select(i =>
            $"{i.Name} ({i.Quantity:0.##} x {i.UnitPrice:N2} {i.CurrencyCode})"));

        var createdCount = 0;
        foreach (var payment in validPayments)
        {
            var accountName = accounts.TryGetValue(payment.AccountId, out var acc) ? acc.Name : "Cuenta";
            var description = validPayments.Count == 1
                ? $"Mercado en {payee.Name}: {itemsSummary}"
                : $"Mercado en {payee.Name} ({accountName}): {itemsSummary}";

            await _transactionService.CreateAsync(new CreateTransactionRequest(
                AccountId: payment.AccountId,
                DestinationAccountId: null,
                CategoryId: category.Id,
                PayeeId: payee.Id,
                Type: TransactionType.Expense,
                Amount: payment.Amount,
                Date: request.Date,
                Description: description.Length > 240 ? description[..240] : description,
                Reference: string.IsNullOrWhiteSpace(request.Reference) ? "Lista de mercado" : request.Reference.Trim(),
                IsReconciled: request.IsReconciled
            ));

            createdCount++;
        }

        if (request.RemoveCheckedItems)
        {
            foreach (var purchased in checkedItems)
            {
                await DeleteItemAsync(purchased.Id);
            }
        }

        var remainingCount = request.RemoveCheckedItems
            ? allItems.Count - checkedItems.Count
            : allItems.Count;

        return new ShoppingCheckoutResultDto(
            PayeeId: payee.Id,
            PayeeName: payee.Name,
            CategoryId: category.Id,
            CategoryName: category.Name,
            TransactionsCreatedCount: createdCount,
            PurchasedItemsCount: checkedItems.Count,
            RemainingItemsCount: remainingCount
        );
    }

    private async Task<ShoppingItemRecord?> GetRecordByIdAsync(Guid id)
    {
        var rawItems = await _jsRuntime.InvokeAsync<List<ShoppingItemRecord>>("sysnetDb.getAll", StoreName)
                       ?? new List<ShoppingItemRecord>();
        return rawItems.FirstOrDefault(x => x.Id == id);
    }

    private async Task<PayeeDto> ResolveOrCreateStorePayeeAsync(string storeName)
    {
        var payees = await _payeeService.GetAllAsync();
        var match = payees.FirstOrDefault(p =>
            !p.IsArchived &&
            string.Equals(p.Name.Trim(), storeName, StringComparison.OrdinalIgnoreCase));

        if (match is not null)
        {
            return match;
        }

        return await _payeeService.CreateAsync(new CreatePayeeRequest(
            Name: storeName,
            DefaultCategoryId: null,
            Notes: "Tienda registrada desde Lista de Mercado"
        ));
    }

    private async Task<CategoryDto> ResolveOrCreateMercadoCategoryAsync()
    {
        var categories = (await _categoryService.GetAllAsync()).Where(c => !c.IsArchived).ToList();

        var mercadoExact = categories.FirstOrDefault(c =>
            string.Equals(c.Name.Trim(), "Mercado", StringComparison.OrdinalIgnoreCase));
        if (mercadoExact is not null)
        {
            return mercadoExact;
        }

        var supermercado = categories.FirstOrDefault(c =>
            string.Equals(c.Name.Trim(), "Supermercado", StringComparison.OrdinalIgnoreCase));
        if (supermercado is not null)
        {
            return supermercado;
        }

        var alimentacionParent = categories.FirstOrDefault(c =>
            c.ParentCategoryId is null &&
            string.Equals(c.Name.Trim(), "Alimentacion", StringComparison.OrdinalIgnoreCase));

        return await _categoryService.CreateAsync(new CreateCategoryRequest(
            Name: "Mercado",
            Kind: CategoryKind.Expense,
            ParentCategoryId: alimentacionParent?.Id,
            ColorHex: alimentacionParent?.ColorHex ?? "#e55353",
            Icon: null
        ));
    }

    private static ShoppingListItemDto MapToDto(ShoppingItemRecord r) => new(
        Id: r.Id,
        Name: r.Name,
        Notes: r.Notes,
        IsChecked: r.IsChecked,
        Quantity: r.Quantity,
        UnitPrice: r.UnitPrice,
        CurrencyCode: r.CurrencyCode,
        SortOrder: r.SortOrder,
        CreatedAt: r.CreatedAt,
        UpdatedAt: r.UpdatedAt
    );

    private sealed record ShoppingItemRecord
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string? Notes { get; init; }
        public bool IsChecked { get; init; }
        public decimal Quantity { get; init; } = 1m;
        public decimal UnitPrice { get; init; }
        public string CurrencyCode { get; init; } = "USD";
        public int SortOrder { get; init; }
        public DateTime CreatedAt { get; init; }
        public DateTime UpdatedAt { get; init; }
    }
}