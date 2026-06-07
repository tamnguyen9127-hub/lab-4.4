using Microsoft.EntityFrameworkCore;
using ShopApi.Data;
using ShopApi.DTOs;
using ShopApi.Models;

namespace ShopApi.Services;

public class InsufficientStockException(string message) : Exception(message);

public class OrderService(AppDbContext db) : IOrderService
{
    public async Task<OrderResponse> CreateOrderAsync(CreateOrderDto dto, CancellationToken ct = default)
    {
        var cart = await db.Carts
            .Include(c => c.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.Id == dto.CartId, ct)
            ?? throw new ArgumentException("Cart not found", nameof(dto));

        if (!cart.Items.Any())
            throw new ArgumentException("Cart is empty", nameof(dto));

        // Atomic stock check and decrement
        foreach (var item in cart.Items)
        {
            if (item.Product is null)
                throw new InvalidOperationException("Product not found for cart item");

            if (item.Product.Stock < item.Quantity)
                throw new InsufficientStockException(
                    $"Insufficient stock for '{item.Product.Name}': requested {item.Quantity}, available {item.Product.Stock}");
        }

        foreach (var item in cart.Items)
            item.Product!.Stock -= item.Quantity;

        var total = cart.Items.Sum(i => i.Quantity * i.UnitPrice);
        var order = new Order
        {
            Id = Guid.NewGuid(),
            CartId = dto.CartId,
            CustomerName = dto.Customer.Name,
            CustomerEmail = dto.Customer.Email,
            ShippingAddress = dto.Customer.Address,
            Total = total,
            CreatedAt = DateTime.UtcNow,
            Status = "Pending"
        };

        db.Orders.Add(order);
        await db.SaveChangesAsync(ct);

        return MapToResponse(order);
    }

    public async Task<OrderResponse?> GetOrderAsync(Guid id, CancellationToken ct = default)
    {
        var order = await db.Orders.AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == id, ct);
        return order is null ? null : MapToResponse(order);
    }

    private static OrderResponse MapToResponse(Order o) =>
        new(o.Id, o.CartId, o.CustomerName, o.CustomerEmail,
            o.ShippingAddress, o.Total, o.CreatedAt, o.Status);
}
