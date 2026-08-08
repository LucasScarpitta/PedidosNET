using OrdersApi.Entities;

namespace OrdersApi.Data;

public static class DbSeeder
{
    public static void Seed(OrdersDbContext db)
    {
        if (db.Customers.Any()) return;

        var customers = Enumerable.Range(1, 10)
            .Select(i => new Customer { Name = $"Cliente {i}", Email = $"cliente{i}@example.com" })
            .ToList();
        db.Customers.AddRange(customers);
        db.SaveChanges();

        var orders = new List<Order>();
        for (var i = 0; i < 50; i++)
        {
            orders.Add(new Order
            {
                CustomerId = customers[i % 10].Id,
                OrderDate = DateTime.UtcNow.Date.AddDays(-Random.Shared.Next(0, 365)),
                TotalAmount = Math.Round((decimal)(Random.Shared.NextDouble() * 490 + 10), 2)
            });
        }
        db.Orders.AddRange(orders);
        db.SaveChanges();
    }
}
