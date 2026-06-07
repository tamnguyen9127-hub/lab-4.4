using ShopApi.DTOs;

namespace ShopApi.Services;

public interface IProductService
{
    Task<PagedResult<ProductResponse>> SearchAsync(ProductSearchQuery query, CancellationToken ct = default);
    Task<ProductResponse?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<ProductResponse> CreateAsync(CreateProductDto dto, CancellationToken ct = default);
    Task<ProductResponse?> UpdateAsync(Guid id, UpdateProductDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);
}
