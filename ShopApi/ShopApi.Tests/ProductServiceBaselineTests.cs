using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ShopApi.Data;
using ShopApi.DTOs;
using ShopApi.Models;
using ShopApi.Services;

namespace ShopApi.Tests;

public class ProductServiceBaselineTests
{
    private static AppDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task SearchAsync_WithNoQuery_ReturnsAllProducts()
    {
        // Arrange
        await using var db = CreateDb();
        var cat = new Category { Id = Guid.NewGuid(), Name = "Electronics", Slug = "electronics" };
        db.Categories.Add(cat);
        db.Products.AddRange(
            new Product { Id = Guid.NewGuid(), Name = "Phone", Price = 100, Stock = 5, CategoryId = cat.Id },
            new Product { Id = Guid.NewGuid(), Name = "Laptop", Price = 200, Stock = 3, CategoryId = cat.Id }
        );
        await db.SaveChangesAsync();
        var svc = new ProductService(db);

        // Act
        var result = await svc.SearchAsync(new ProductSearchQuery());

        // Assert
        result.Total.Should().Be(2);
        result.Items.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ReturnsProduct()
    {
        // Arrange
        await using var db = CreateDb();
        var cat = new Category { Id = Guid.NewGuid(), Name = "Electronics", Slug = "electronics" };
        db.Categories.Add(cat);
        var product = new Product { Id = Guid.NewGuid(), Name = "Phone", Price = 100, Stock = 5, CategoryId = cat.Id };
        db.Products.Add(product);
        await db.SaveChangesAsync();
        var svc = new ProductService(db);

        // Act
        var result = await svc.GetByIdAsync(product.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Name.Should().Be("Phone");
    }

    [Fact]
    public async Task GetByIdAsync_WithInvalidId_ReturnsNull()
    {
        // Arrange
        await using var db = CreateDb();
        var svc = new ProductService(db);

        // Act
        var result = await svc.GetByIdAsync(Guid.NewGuid());

        // Assert
        result.Should().BeNull();
    }
}
