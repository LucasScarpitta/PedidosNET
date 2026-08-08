namespace OrdersApi.Services;

public class OrderService : IOrderService
{
    private int _count;

    public Task<int> GetOrderCountAsync()
    {
        var count = Interlocked.Increment(ref _count);
        return Task.FromResult(count);
    }
}
