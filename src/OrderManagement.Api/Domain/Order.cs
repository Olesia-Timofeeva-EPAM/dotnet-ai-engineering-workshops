namespace OrderManagement.Api.Domain;

public sealed class Order
{
    public int Id { get; set; }
    public required string CustomerId { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public List<OrderItem> Items { get; set; } = [];

    public decimal Total => Items.Sum(item => item.Quantity * item.UnitPrice);
}

public sealed class OrderItem
{
    public required string ProductId { get; set; }
    public required string ProductName { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public enum OrderStatus
{
    Pending,
    Processing,
    Shipped,
    Delivered,
    Cancelled
}
