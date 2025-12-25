
using Blazored.LocalStorage;
using GreenSite.Data;
using System.Globalization;

namespace GreenSite.Services.CartService
{
    public class CartService : ICartService
    {

        public CartService(ILocalStorageService storageService, IDbContextFactory<DataContext> factory) {
            _localStorage = storageService;
            _factory = factory;
        }    
        private readonly ILocalStorageService _localStorage;
        private readonly IDbContextFactory<DataContext> _factory;

        public event Action? OnChange;
        private const string CartKey = "cart";

        public async Task AddToCart(CartItem cartItem)
        {
            var cart = await GetCart();

            var existingItem = cart.FirstOrDefault(x =>
                x.PlantId == cartItem.PlantId);

            if (existingItem != null)
            {
                existingItem.Quantity += cartItem.Quantity;
            }
            else
            {
                cart.Add(cartItem);
            }

            await SaveCart(cart);
            OnChange?.Invoke();
        }

        public async Task<List<CartItem>> GetCartItems()
        {
            return await GetCart();
        }

        public async Task<ServiceResponse<List<CartProductResponse>>> GetCartProducts(List<CartItem> cartItems)
        {
            using var context = _factory.CreateDbContext();
            var result = new ServiceResponse<List<CartProductResponse>>
            {
                Data = new List<CartProductResponse>()
            };

            foreach (var item in cartItems)
            {
                var product = await context.Plants
                    .Where(p => p.Id == item.PlantId)
                    .FirstOrDefaultAsync();

                if (product == null)
                {
                    continue;
                }

                var cartProduct = new CartProductResponse
                {
                    ProductId = product.Id,
                    Name = product.Name,
                    ImageUrl = product.ImageUrl,
                    Price = product.Price,

                    Quantity = item.Quantity
                };

                result.Data.Add(cartProduct);
            }

            return result;
        }


        public async Task<int> GetCartItemsCount()
        {
            var cart = await GetCart();
            return cart.Sum(x => x.Quantity);
        }

        public async Task RemoveFromCart(int plantId)
        {
            var cart = await GetCart();
            var item = cart.FirstOrDefault(x =>
                x.PlantId == plantId);

            if (item != null)
            {
                cart.Remove(item);
                await SaveCart(cart);
                OnChange?.Invoke();
            }
        }

        public async Task UpdateQuantity(int plantId, int quantity)
        {
            var cart = await GetCart();
            var item = cart.FirstOrDefault(x =>
                x.PlantId == plantId);

            if (item != null)
            {

                item.Quantity = quantity;

                await SaveCart(cart);
                OnChange?.Invoke();
            }
        }

        public async Task ClearCart()
        {
            await _localStorage.RemoveItemAsync(CartKey);
            OnChange?.Invoke();
        }

        private async Task<List<CartItem>> GetCart()
        {
            var cart = await _localStorage.GetItemAsync<List<CartItem>>(CartKey);
            return cart ?? new List<CartItem>();
        }

        private async Task SaveCart(List<CartItem> cart)
        {
            await _localStorage.SetItemAsync(CartKey, cart);
        }
    }
}
