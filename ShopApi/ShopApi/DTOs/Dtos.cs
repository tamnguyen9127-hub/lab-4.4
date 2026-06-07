namespace ShopApi.DTOs;

public record CreateProductDto(
    string Name,
    string Description,
    decimal Price,
    int Stock,
    Guid CategoryId,
    string ImageUrl);

public record UpdateProductDto(
    string Name,
    string Description,
    decimal Price,
    int Stock,
    Guid CategoryId,
    string ImageUrl);

public record ProductResponse(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    int Stock,
    Guid CategoryId,
    string CategoryName,
    string ImageUrl,
    DateTime CreatedAt);

public record PagedResult<T>(IReadOnlyList<T> Items, int Total, int Page, int PageSize)
{
    public int TotalPages => (int)Math.Ceiling(Total / (double)PageSize);
}

public record ProductSearchQuery(
    string? Q = null,
    Guid? CategoryId = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    string? Sort = null,
    int Page = 1,
    int PageSize = 20);

// Category DTOs
public record CategoryResponse(Guid Id, string Name, string Slug);

// Cart DTOs
public record CreateCartResponse(Guid CartId);
public record AddCartItemDto(Guid ProductId, int Quantity);
public record UpdateCartItemDto(int Quantity);

public record CartItemResponse(
    Guid ProductId,
    string ProductName,
    string ProductImageUrl,
    int Quantity,
    decimal UnitPrice,
    decimal LineTotal);

public record CartResponse(
    Guid CartId,
    IReadOnlyList<CartItemResponse> Items,
    decimal Total);

// Order DTOs
public record CustomerDto(string Name, string Email, string Address);
public record CreateOrderDto(Guid CartId, CustomerDto Customer);
public record OrderResponse(
    Guid Id,
    Guid CartId,
    string CustomerName,
    string CustomerEmail,
    string ShippingAddress,
    decimal Total,
    DateTime CreatedAt,
    string Status);
