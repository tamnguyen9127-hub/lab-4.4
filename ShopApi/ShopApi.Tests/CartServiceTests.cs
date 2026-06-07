using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ShopApi.Data;
using ShopApi.DTOs;
using ShopApi.Models;
using ShopApi.Services;

namespace ShopApi.Tests;

public class CartServiceTests
{
    private static AppDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    private static async Task<(AppDbContext db, Product product)> SeedProductAsync(decimal price = 99m, int stock = 10)
    {
        var db = CreateDb();
        var cat = new Category { Id = Guid.NewGuid(), Name = "Cat", Slug = "cat" };
        db.Categories.Add(cat);
        var product = new Product { Id = Guid.NewGuid(), Name = "Widget", Price = price, Stock = stock, CategoryId = cat.Id };
        db.Products.Add(product);
        await db.SaveChangesAsync();
        return (db, product);
    }

    // ── CreateCartAsync ───────────────────────────────────────────────

    [Fact]
    public async Task CreateCartAsync_ReturnsNewCartId()
    {
        // Arrange
        await using var db = CreateDb();
        var svc = new CartService(db);

        // Act
        var result = await svc.CreateCartAsync();

        // Assert
        result.CartId.Should().NotBeEmpty();
        db.Carts.Count().Should().Be(1);
    }

    [Fact]
    public async Task CreateCartAsync_SupportsCancellation()
    {
        // Arrange
        await using var db = CreateDb();
        var svc = new CartService(db);
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => svc.CreateCartAsync(cts.Token));
    }

    // ── GetCartAsync ──────────────────────────────────────────────────

    [Fact]
    public async Task GetCartAsync_WithUnknownId_ReturnsNull()
    {
        // Arrange
        await using var db = CreateDb();
        var svc = new CartService(db);

        // Act
        var result = await svc.GetCartAsync(Guid.NewGuid());

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetCartAsync_WithEmptyCart_ReturnsTotalZero()
    {
        // Arrange
        await using var db = CreateDb();
        var cart = new Cart { Id = Guid.NewGuid(), CreatedAt = DateTime.UtcNow };
        db.Carts.Add(cart);
        await db.SaveChangesAsync();
        var svc = new CartService(db);

        // Act
        var result = await svc.GetCartAsync(cart.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Total.Should().Be(0);
        result.Items.Should().BeEmpty();
    }

    // ── AddItemAsync ──────────────────────────────────────────────────

    [Fact]
    public async Task AddItemAsync_WithNewProduct_AddsLineItem()
    {
        // Arrange
        var (db, product) = await SeedProductAsync();
        await using (db)
        {
            var cart = new Cart { Id = Guid.NewGuid(), CreatedAt = DateTime.UtcNow };
            db.Carts.Add(cart);
            await db.SaveChangesAsync();
            var svc = new CartService(db);

            // Act
            var result = await svc.AddItemAsync(cart.Id, new AddCartItemDto(product.Id, 2));

            // Assert
            result.Should().NotBeNull();
            result!.Items.Should().HaveCount(1);
            result.Items[0].Quantity.Should().Be(2);
            result.Total.Should().Be(2 * product.Price);
        }
    }

    [Fact]
    public async Task AddItemAsync_WithExistingProduct_AccumulatesQuantity()
    {
        // Arrange
        var (db, product) = await SeedProductAsync();
        await using (db)
        {
            var cart = new Cart { Id = Guid.NewGuid(), CreatedAt = DateTime.UtcNow };
            db.Carts.Add(cart);
            await db.SaveChangesAsync();
            var svc = new CartService(db);

            // Act
            await svc.AddItemAsync(cart.Id, new AddCartItemDto(product.Id, 1));
            var result = await svc.AddItemAsync(cart.Id, new AddCartItemDto(product.Id, 3));

            // Assert
            result!.Items.Should().HaveCount(1);
            result.Items[0].Quantity.Should().Be(4);
        }
    }

    [Fact]
    public async Task AddItemAsync_WithUnknownCart_ReturnsNull()
    {
        // Arrange
        var (db, product) = await SeedProductAsync();
        await using (db)
        {
            var svc = new CartService(db);

            // Act
            var result = await svc.AddItemAsync(Guid.NewGuid(), new AddCartItemDto(product.Id, 1));

            // Assert
            result.Should().BeNull();
        }
    }

    [Fact]
    public async Task AddItemAsync_WithUnknownProduct_ReturnsNull()
    {
        // Arrange
        await using var db = CreateDb();
        var cart = new Cart { Id = Guid.NewGuid(), CreatedAt = DateTime.UtcNow };
        db.Carts.Add(cart);
        await db.SaveChangesAsync();
        var svc = new CartService(db);

        // Act
        var result = await svc.AddItemAsync(cart.Id, new AddCartItemDto(Guid.NewGuid(), 1));

        // Assert
        result.Should().BeNull();
    }

    // ── UpdateItemAsync ───────────────────────────────────────────────

    [Fact]
    public async Task UpdateItemAsync_WithValidItem_ChangesQuantity()
    {
        // Arrange
        var (db, product) = await SeedProductAsync();
        await using (db)
        {
            var cart = new Cart { Id = Guid.NewGuid(), CreatedAt = DateTime.UtcNow };
            db.Carts.Add(cart);
            await db.SaveChangesAsync();
            var svc = new CartService(db);
            await svc.AddItemAsync(cart.Id, new AddCartItemDto(product.Id, 1));

            // Act
            var result = await svc.UpdateItemAsync(cart.Id, product.Id, new UpdateCartItemDto(5));

            // Assert
            result!.Items[0].Quantity.Should().Be(5);
        }
    }

    // ── RemoveItemAsync ───────────────────────────────────────────────

    [Fact]
    public async Task RemoveItemAsync_WithValidItem_RemovesLine()
    {
        // Arrange
        var (db, product) = await SeedProductAsync();
        await using (db)
        {
            var cart = new Cart { Id = Guid.NewGuid(), CreatedAt = DateTime.UtcNow };
            db.Carts.Add(cart);
            await db.SaveChangesAsync();
            var svc = new CartService(db);
            await svc.AddItemAsync(cart.Id, new AddCartItemDto(product.Id, 1));

            // Act
            var result = await svc.RemoveItemAsync(cart.Id, product.Id);

            // Assert
            result!.Items.Should().BeEmpty();
        }
    }

    [Fact]
    public async Task RemoveItemAsync_WithUnknownCart_ReturnsNull()
    {
        // Arrange
        await using var db = CreateDb();
        var svc = new CartService(db);

        // Act
        var result = await svc.RemoveItemAsync(Guid.NewGuid(), Guid.NewGuid());

        // Assert
        result.Should().BeNull();
    }
}
