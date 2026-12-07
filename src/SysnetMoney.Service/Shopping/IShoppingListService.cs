using SysnetMoney.Types.Shopping;

namespace SysnetMoney.Service.Shopping;

public interface IShoppingListService
{
    Task<IReadOnlyList<ShoppingListItemDto>> GetAllAsync();
    Task<ShoppingListItemDto> AddItemAsync(CreateShoppingItemRequest request);
    Task<ShoppingListItemDto> UpdateItemAsync(UpdateShoppingItemRequest request);
    Task<ShoppingListItemDto> SelectItemAsync(SelectShoppingItemRequest request);
    Task<ShoppingListItemDto> UncheckItemAsync(Guid id);
    Task DeleteItemAsync(Guid id);
    Task<ShoppingCheckoutResultDto> CheckoutAsync(CheckoutShoppingListRequest request);
}