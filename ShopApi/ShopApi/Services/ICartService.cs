using ShopApi.DTOs;

namespace ShopApi.Services;

public interface ICartService
{
    Task<CreateCartResponse> CreateCartAsync(CancellationToken ct = default);
    Task<CartResponse?> GetCartAsync(Guid cartId, CancellationToken ct = default);
    Task<CartResponse?> AddItemAsync(Guid cartId, AddCartItemDto dto, CancellationToken ct = default);
    Task<CartResponse?> UpdateItemAsync(Guid cartId, Guid productId, UpdateCartItemDto dto, CancellationToken ct = default);
    Task<CartResponse?> RemoveItemAsync(Guid cartId, Guid productId, CancellationToken ct = default);
}
