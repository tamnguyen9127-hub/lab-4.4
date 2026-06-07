using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ShopApi.Data;
using ShopApi.DTOs;
using ShopApi.Models;
using ShopApi.Services;

namespace ShopApi.Tests;

public class OrderServiceTests
{
    private static AppDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    private static CustomerDto TestCustomer => new("Alice", "alice@example.com", "123 Main St, City, Country");

    private static async Task<(AppDbContext db, Cart cart, Product product)> SeedCartWithProductAsync(
        int productStock = 10, int cartQty = 2)
    {
        var db = CreateDb();
        var cat = new Category { Id = Guid.NewGuid(), Name = "Cat", Slug = "cat" };
        db.Categories.Add(cat);

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = "Widget",
            Price = 100m,
            Stock = productStock,
            CategoryId = cat.Id
        };
        db.Products.Add(product);

        var cart = new Cart { Id = Guid.NewGuid(), CreatedAt = DateTime.UtcNow };
        db.Carts.Add(cart);

        await db.SaveChangesAsync();

        // Load cart with tracking for mutation
        var trackedCart = await db.Carts.Include(c => c.Items).FirstAsync(c => c.Id == cart.Id);
        trackedCart.Items.Add(new CartItem
        {
            CartId = cart.Id,
            ProductId = product.Id,
            Quantity = cartQty,
            UnitPrice = product.Price
        });
        await db.SaveChangesAsync();

        return (db, cart, product);
    }

    // ── CreateOrderAsync ───────────────────────────────────────────────

    [Fact]
    public async Task CreateOrderAsync_HappyPath_ReturnsOrderAndDecrementsStock()
    {
        // Arrange
        var (db, cart, product) = await SeedCartWithProductAsync(productStock: 5, cartQty: 2);
        await using (db)
        {
            var svc = new OrderService(db);
            var dto = new CreateOrderDto(cart.Id, TestCustomer);

            // Act
            var result = await svc.CreateOrderAsync(dto);

            // Assert
            result.Should().NotBeNull();
            result.Total.Should().Be(200m);
            result.CustomerName.Should().Be("Alice");
            result.Status.Should().Be("Pending");

            var updatedProduct = await db.Products.FindAsync(product.Id);
            updatedProduct!.Stock.Should().Be(3); // 5 - 2
        }
    }

    [Fact]
    public async Task CreateOrderAsync_WhenCartNotFound_ThrowsArgumentException()
    {
        // Arrange
        await using var db = CreateDb();
        var svc = new OrderService(db);
        var dto = new CreateOrderDto(Guid.NewGuid(), TestCustomer);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => svc.CreateOrderAsync(dto));
    }

    [Fact]
    public async Task CreateOrderAsync_WhenCartIsEmpty_ThrowsArgumentException()
    {
        // Arrange
        await using var db = CreateDb();
        var cart = new Cart { Id = Guid.NewGuid(), CreatedAt = DateTime.UtcNow };
        db.Carts.Add(cart);
        await db.SaveChangesAsync();
        var svc = new OrderService(db);
        var dto = new CreateOrderDto(cart.Id, TestCustomer);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => svc.CreateOrderAsync(dto));
    }

    [Fact]
    public async Task CreateOrderAsync_WhenInsufficientStock_ThrowsInsufficientStockException()
    {
        // Arrange — product has stock 1, cart requests 3
        var (db, cart, _) = await SeedCartWithProductAsync(productStock: 1, cartQty: 3);
        await using (db)
        {
            var svc = new OrderService(db);
            var dto = new CreateOrderDto(cart.Id, TestCustomer);

            // Act & Assert
            await Assert.ThrowsAsync<InsufficientStockException>(() => svc.CreateOrderAsync(dto));
        }
    }

    [Fact]
    public async Task CreateOrderAsync_SupportsCancellation()
    {
        // Arrange
        var (db, cart, _) = await SeedCartWithProductAsync();
        await using (db)
        {
            var svc = new OrderService(db);
            using var cts = new CancellationTokenSource();
            cts.Cancel();

            // Act & Assert
            await Assert.ThrowsAnyAsync<OperationCanceledException>(
                () => svc.CreateOrderAsync(new CreateOrderDto(cart.Id, TestCustomer), cts.Token));
        }
    }

    // ── GetOrderAsync ──────────────────────────────────────────────────

    [Fact]
    public async Task GetOrderAsync_WithUnknownId_ReturnsNull()
    {
        // Arrange
        await using var db = CreateDb();
        var svc = new OrderService(db);

        // Act
        var result = await svc.GetOrderAsync(Guid.NewGuid());

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetOrderAsync_AfterCreate_ReturnsOrder()
    {
        // Arrange
        var (db, cart, _) = await SeedCartWithProductAsync();
        await using (db)
        {
            var svc = new OrderService(db);
            var created = await svc.CreateOrderAsync(new CreateOrderDto(cart.Id, TestCustomer));

            // Act
            var result = await svc.GetOrderAsync(created.Id);

            // Assert
            result.Should().NotBeNull();
            result!.Id.Should().Be(created.Id);
            result.Status.Should().Be("Pending");
        }
    }
}
