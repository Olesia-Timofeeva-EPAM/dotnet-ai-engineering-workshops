using OrderManagement.Api.Domain;

namespace OrderManagement.Api.DTOs;

public sealed record OrderResponse(
    int Id,
    string CustomerId,
    OrderStatus Status,
    DateTimeOffset CreatedAtUtc,
    IReadOnlyList<OrderItemResponse> Items,
    decimal Total)
{
    public static OrderResponse From(Order order) =>
        new(
            order.Id,
            order.CustomerId,
            order.Status,
            order.CreatedAtUtc,
            order.Items.Select(item => new OrderItemResponse(
                item.ProductId,
                item.ProductName,
                item.Quantity,
                item.UnitPrice)).ToArray(),
            order.Total);
}

public sealed record OrderItemResponse(
    string ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice);
