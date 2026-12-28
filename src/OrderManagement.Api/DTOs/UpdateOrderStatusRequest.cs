using OrderManagement.Api.Domain;

namespace OrderManagement.Api.DTOs;

public sealed record UpdateOrderStatusRequest(OrderStatus Status);
