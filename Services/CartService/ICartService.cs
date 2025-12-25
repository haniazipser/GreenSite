namespace GreenSite.Services.CartService
{
    public interface ICartService
    {
        event Action? OnChange;

        Task AddToCart(CartItem cartItem);
        Task<List<CartItem>> GetCartItems();
        Task<ServiceResponse<List<CartProductResponse>>> GetCartProducts(List<CartItem> cartItems);
        Task RemoveFromCart(int plantId);
        //Task<int> GetCartItemsCount();
        //Task RemoveFromCart(int plantId, int plantTypeId);
        Task UpdateQuantity(int plantId, int quantity);
        //Task ClearCart();
    }
}
