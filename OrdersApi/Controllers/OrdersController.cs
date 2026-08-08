using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrdersApi.Data;
using OrdersApi.Entities;
using OrdersApi.Services;

namespace OrdersApi.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly OrdersDbContext _context;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(
        IOrderService orderService,
        OrdersDbContext context,
        ILogger<OrdersController> logger)
    {
        _orderService = orderService;
        _context = context;
        _logger = logger;
    }

    [HttpGet("count")]
    public async Task<ActionResult<int>> GetCount()
    {
        var count = await _orderService.GetOrderCountAsync();
        return Ok(count);
    }

    [HttpGet("tracked")]
    public async Task<ActionResult<IEnumerable<Order>>> GetTracked()
    {
        var orders = await _context.Orders.OrderByDescending(o => o.OrderDate).ToListAsync();
        var trackedCount = _context.ChangeTracker.Entries().Count();
        _logger.LogInformation("GET /api/orders/tracked — ChangeTracker entries: {Count}", trackedCount);
        return Ok(new { trackedCount, orders });
    }

    [HttpGet("notracking")]
    public async Task<ActionResult<IEnumerable<Order>>> GetNoTracking()
    {
        var orders = await _context.Orders.AsNoTracking()
            .OrderByDescending(o => o.OrderDate).ToListAsync();
        var trackedCount = _context.ChangeTracker.Entries().Count();
        _logger.LogInformation("GET /api/orders/notracking — ChangeTracker entries: {Count}", trackedCount);
        return Ok(new { trackedCount, orders });
    }
}
