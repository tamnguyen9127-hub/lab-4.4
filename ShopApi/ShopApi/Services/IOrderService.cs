using ShopApi.DTOs;

namespace ShopApi.Services;

public interface IOrderService
{
    Task<OrderResponse> CreateOrderAsync(CreateOrderDto dto, CancellationToken ct = default);
    Task<OrderResponse?> GetOrderAsync(Guid id, CancellationToken ct = default);
}
