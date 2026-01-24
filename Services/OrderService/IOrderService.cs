namespace GreenSite.Services.OrderService
{
    public interface IOrderService
    {
        Task<ServiceResponse<int>> PlaceOrder();
        Task<ServiceResponse<List<Order>>> GetMyOrders();
    }
}
