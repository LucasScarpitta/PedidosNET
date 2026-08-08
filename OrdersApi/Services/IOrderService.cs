namespace OrdersApi.Services;

public interface IOrderService
{
    Task<int> GetOrderCountAsync();
}
