using OrderManagement.Api.Domain;
using OrderManagement.Api.DTOs;

namespace OrderManagement.Api.Services;

public interface IOrderService
{
    Task<IReadOnlyList<OrderResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<OrderResponse?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<IReadOnlyList<OrderResponse>> GetByStatusAsync(OrderStatus status, CancellationToken cancellationToken);
    Task<OrderResponse> CreateAsync(CreateOrderRequest request, CancellationToken cancellationToken);
    Task<OrderResponse?> UpdateStatusAsync(int id, OrderStatus status, CancellationToken cancellationToken);
}
