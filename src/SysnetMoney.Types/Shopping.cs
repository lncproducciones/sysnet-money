namespace SysnetMoney.Types.Shopping;

public sealed record ShoppingListItemDto(
    Guid Id,
    string Name,
    string? Notes,
    bool IsChecked,
    decimal Quantity,
    decimal UnitPrice,
    string CurrencyCode,
    int SortOrder,
    DateTime CreatedAt,
    DateTime UpdatedAt
)
{
    public decimal LineTotal => Quantity * UnitPrice;
}

public sealed record CreateShoppingItemRequest(
    string Name,
    string? Notes,
    decimal Quantity = 1m,
    decimal UnitPrice = 0m,
    string CurrencyCode = "USD"
);

public sealed record UpdateShoppingItemRequest(
    Guid Id,
    string Name,
    string? Notes,
    bool IsChecked,
    decimal Quantity,
    decimal UnitPrice,
    string CurrencyCode
);

public sealed record SelectShoppingItemRequest(
    Guid Id,
    decimal Quantity,
    decimal UnitPrice,
    string CurrencyCode
);

public sealed record ShoppingPaymentSplitRequest(
    Guid AccountId,
    decimal Amount,
    string CurrencyCode
);

public sealed record CheckoutShoppingListRequest(
    string StoreName,
    DateTime Date,
    string? Reference,
    bool IsReconciled,
    IReadOnlyList<ShoppingPaymentSplitRequest> Payments,
    bool RemoveCheckedItems = true
);

public sealed record ShoppingCheckoutResultDto(
    Guid PayeeId,
    string PayeeName,
    Guid CategoryId,
    string CategoryName,
    int TransactionsCreatedCount,
    int PurchasedItemsCount,
    int RemainingItemsCount
);