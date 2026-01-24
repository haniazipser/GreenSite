using GreenSite.Data;
using System.Security.Claims;

namespace GreenSite.Services.OrderService
{
    public class OrderService : IOrderService
    {
        private readonly DataContext _context;
        private readonly CustomAuthenticationService _authService;
        private readonly ICartService _cartService;

        public OrderService(
            DataContext context,
            CustomAuthenticationService authService,
            ICartService cartService)
        {
            _context = context;
            _authService = authService;
            _cartService = cartService;
        }

        private string? GetUserId()
        {
            var user = _authService.CurrentUser;

            Console.WriteLine($"=== DEBUG GetUserId ===");
            Console.WriteLine($"User is null: {user == null}");
            Console.WriteLine($"Identity is null: {user?.Identity == null}");
            Console.WriteLine($"Identity Name: {user?.Identity?.Name}");
            Console.WriteLine($"IsAuthenticated: {user?.Identity?.IsAuthenticated}");


            if (user?.Identity?.IsAuthenticated == true)
            {
                Console.WriteLine("User claims:");
                foreach (var claim in user.Claims)
                {
                    Console.WriteLine($"  {claim.Type} = {claim.Value}");
                }

                return user.FindFirstValue(ClaimTypes.NameIdentifier);
            }
            return null;
        }

        public async Task<ServiceResponse<int>> PlaceOrder()
        {
            var response = new ServiceResponse<int>();

            var user = _authService.CurrentUser;
            if (user == null)
            {
                response.Success = false;
                response.Message = "User not authenticated";
                return response;
            }

            var cartItems = await _cartService.GetCartItems();
            if (!cartItems.Any())
            {
                response.Success = false;
                response.Message = "Cart is empty";
                return response;
            }

            var order = new Order
            {
                UserId = GetUserId(),
                CreatedAt = DateTime.UtcNow,
                Status = OrderStatus.PENDING,
                Items = new List<OrderItem>()
            };

            foreach (var item in cartItems)
            {
                var plant = await _context.Plants
                    .FirstOrDefaultAsync(p => p.Id == item.PlantId);

                if (plant == null)
                    continue;

                order.Items.Add(new OrderItem
                {
                    PlantId = plant.Id,
                    PlantName = plant.Name,
                    Price = plant.Price,
                    Quantity = item.Quantity
                });
            }

            order.TotalPrice = order.Items.Sum(i => i.Price * i.Quantity);

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            await _cartService.ClearCart(); 

            response.Data = order.Id;
            return response;
        }

        public async Task<ServiceResponse<List<Order>>> GetMyOrders()
        {
            var response = new ServiceResponse<List<Order>>();

            var user = _authService.CurrentUser;
            if (user == null)
            {
                response.Success = false;
                response.Message = "User not authenticated";
                return response;
            }

            response.Data = await _context.Orders
                .Include(o => o.Items)
                .Where(o => o.UserId == GetUserId())
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return response;
        }
    }
}

