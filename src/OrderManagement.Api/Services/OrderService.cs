using OrderManagement.Api.Domain;
using OrderManagement.Api.DTOs;
using OrderManagement.Api.Infrastructure;

namespace OrderManagement.Api.Services;

public sealed class OrderService(IOrderRepository repository) : IOrderService
{
    public async Task<IReadOnlyList<OrderResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var orders = await repository.GetAllAsync(cancellationToken);
        return orders.Select(OrderResponse.From).ToArray();
    }

    public async Task<OrderResponse?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var order = await repository.GetByIdAsync(id, cancellationToken);
        return order is null ? null : OrderResponse.From(order);
    }

    public async Task<IReadOnlyList<OrderResponse>> GetByStatusAsync(OrderStatus status, CancellationToken cancellationToken)
    {
        var orders = await repository.GetByStatusAsync(status, cancellationToken);
        return orders.Select(OrderResponse.From).ToArray();
    }

    public async Task<OrderResponse> CreateAsync(CreateOrderRequest request, CancellationToken cancellationToken)
    {
        var order = new Order
        {
            CustomerId = request.CustomerId,
            Items = request.Items.Select(item => new OrderItem
            {
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            }).ToList()
        };

        var created = await repository.AddAsync(order, cancellationToken);
        return OrderResponse.From(created);
    }

    public async Task<OrderResponse?> UpdateStatusAsync(int id, OrderStatus status, CancellationToken cancellationToken)
    {
        var order = await repository.GetByIdAsync(id, cancellationToken);
        if (order is null)
            return null;

        order.Status = status;
        var updated = await repository.UpdateAsync(order, cancellationToken);
        return updated ? OrderResponse.From(order) : null;
    }
}
