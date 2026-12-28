using System.Collections.Concurrent;
using OrderManagement.Api.Domain;

namespace OrderManagement.Api.Infrastructure;

public sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly ConcurrentDictionary<int, Order> _orders = new();
    private int _nextId = 1002;

    public InMemoryOrderRepository()
    {
        _orders[1001] = new Order
        {
            Id = 1001,
            CustomerId = "C-100",
            Status = OrderStatus.Processing,
            CreatedAtUtc = DateTimeOffset.UtcNow.AddDays(-1),
            Items =
            [
                new OrderItem { ProductId = "P-100", ProductName = "Mechanical Keyboard", Quantity = 1, UnitPrice = 89.99m },
                new OrderItem { ProductId = "P-200", ProductName = "USB-C Hub", Quantity = 2, UnitPrice = 34.50m }
            ]
        };

        _orders[1002] = new Order
        {
            Id = 1002,
            CustomerId = "C-101",
            Status = OrderStatus.Shipped,
            CreatedAtUtc = DateTimeOffset.UtcNow.AddDays(-3),
            Items =
            [
                new OrderItem { ProductId = "P-300", ProductName = "Webcam", Quantity = 1, UnitPrice = 59.00m }
            ]
        };
        _nextId = 1003;
    }

    public Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Order>>(_orders.Values.OrderBy(x => x.Id).ToArray());

    public Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        _orders.TryGetValue(id, out var order);
        return Task.FromResult(order);
    }

    public Task<IReadOnlyList<Order>> GetByStatusAsync(OrderStatus status, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Order>>(_orders.Values.Where(x => x.Status == status).OrderBy(x => x.Id).ToArray());

    public Task<Order> AddAsync(Order order, CancellationToken cancellationToken)
    {
        order.Id = Interlocked.Increment(ref _nextId);
        _orders[order.Id] = order;
        return Task.FromResult(order);
    }

    public Task<bool> UpdateAsync(Order order, CancellationToken cancellationToken)
    {
        if (!_orders.ContainsKey(order.Id))
            return Task.FromResult(false);

        _orders[order.Id] = order;
        return Task.FromResult(true);
    }
}
