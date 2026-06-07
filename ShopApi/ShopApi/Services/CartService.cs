using Microsoft.EntityFrameworkCore;
using ShopApi.Data;
using ShopApi.DTOs;
using ShopApi.Models;

namespace ShopApi.Services;

public class CartService(AppDbContext db) : ICartService
{
    public async Task<CreateCartResponse> CreateCartAsync(CancellationToken ct = default)
    {
        var cart = new Cart { Id = Guid.NewGuid(), CreatedAt = DateTime.UtcNow };
        db.Carts.Add(cart);
        await db.SaveChangesAsync(ct);
        return new CreateCartResponse(cart.Id);
    }

    public async Task<CartResponse?> GetCartAsync(Guid cartId, CancellationToken ct = default)
    {
        var cart = await db.Carts.AsNoTracking()
            .Include(c => c.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.Id == cartId, ct);

        return cart is null ? null : MapToResponse(cart);
    }

    public async Task<CartResponse?> AddItemAsync(Guid cartId, AddCartItemDto dto, CancellationToken ct = default)
    {
        var cart = await db.Carts
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.Id == cartId, ct);
        if (cart is null) return null;

        var product = await db.Products.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == dto.ProductId, ct);
        if (product is null) return null;

        var existing = cart.Items.FirstOrDefault(i => i.ProductId == dto.ProductId);
        if (existing is not null)
            existing.Quantity += dto.Quantity;
        else
            cart.Items.Add(new CartItem
            {
                CartId = cartId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                UnitPrice = product.Price
            });

        await db.SaveChangesAsync(ct);
        return await GetCartAsync(cartId, ct);
    }

    public async Task<CartResponse?> UpdateItemAsync(Guid cartId, Guid productId, UpdateCartItemDto dto, CancellationToken ct = default)
    {
        var item = await db.CartItems
            .FirstOrDefaultAsync(i => i.CartId == cartId && i.ProductId == productId, ct);
        if (item is null) return null;

        item.Quantity = dto.Quantity;
        await db.SaveChangesAsync(ct);
        return await GetCartAsync(cartId, ct);
    }

    public async Task<CartResponse?> RemoveItemAsync(Guid cartId, Guid productId, CancellationToken ct = default)
    {
        var item = await db.CartItems
            .FirstOrDefaultAsync(i => i.CartId == cartId && i.ProductId == productId, ct);
        if (item is null) return null;

        db.CartItems.Remove(item);
        await db.SaveChangesAsync(ct);
        return await GetCartAsync(cartId, ct);
    }

    private static CartResponse MapToResponse(Cart cart)
    {
        var items = cart.Items.Select(i => new CartItemResponse(
            i.ProductId,
            i.Product?.Name ?? string.Empty,
            i.Product?.ImageUrl ?? string.Empty,
            i.Quantity,
            i.UnitPrice,
            i.Quantity * i.UnitPrice
        )).ToList();
        var total = items.Sum(i => i.LineTotal);
        return new CartResponse(cart.Id, items, total);
    }
}
