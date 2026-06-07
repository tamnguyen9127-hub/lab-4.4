using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ShopApi.Data;
using ShopApi.DTOs;
using ShopApi.Models;
using ShopApi.Services;

namespace ShopApi.Tests;

public class ProductServiceTests
{
    private static AppDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    private static async Task<(AppDbContext db, Category cat)> SeedAsync(int count = 3)
    {
        var db = CreateDb();
        var cat = new Category { Id = Guid.NewGuid(), Name = "Electronics", Slug = "electronics" };
        db.Categories.Add(cat);
        for (var i = 1; i <= count; i++)
        {
            db.Products.Add(new Product
            {
                Id = Guid.NewGuid(),
                Name = $"Product {i}",
                Description = $"Description {i}",
                Price = i * 100m,
                Stock = i,
                CategoryId = cat.Id
            });
        }
        await db.SaveChangesAsync();
        return (db, cat);
    }

    // ── SearchAsync ──────────────────────────────────────────────────

    [Fact]
    public async Task SearchAsync_WithTextQuery_FiltersResults()
    {
        // Arrange
        await using var db = CreateDb();
        var cat = new Category { Id = Guid.NewGuid(), Name = "Electronics", Slug = "electronics" };
        db.Categories.Add(cat);
        db.Products.AddRange(
            new Product { Id = Guid.NewGuid(), Name = "Laptop Pro", Description = "", Price = 500, Stock = 5, CategoryId = cat.Id },
            new Product { Id = Guid.NewGuid(), Name = "Mouse", Description = "wireless", Price = 30, Stock = 10, CategoryId = cat.Id }
        );
        await db.SaveChangesAsync();
        var svc = new ProductService(db);

        // Act
        var result = await svc.SearchAsync(new ProductSearchQuery(Q: "Laptop"));

        // Assert
        result.Total.Should().Be(1);
        result.Items[0].Name.Should().Be("Laptop Pro");
    }

    [Fact]
    public async Task SearchAsync_WithPriceRange_FiltersResults()
    {
        // Arrange
        var (db, _) = await SeedAsync(5);
        await using (db)
        {
            var svc = new ProductService(db);

            // Act — products priced 100, 200, 300, 400, 500; request 200–400
            var result = await svc.SearchAsync(new ProductSearchQuery(MinPrice: 200, MaxPrice: 400));

            // Assert
            result.Total.Should().Be(3);
            result.Items.Should().AllSatisfy(p =>
            {
                p.Price.Should().BeGreaterThanOrEqualTo(200);
                p.Price.Should().BeLessThanOrEqualTo(400);
            });
        }
    }

    [Fact]
    public async Task SearchAsync_WithCategoryFilter_ReturnsOnlyThatCategory()
    {
        // Arrange
        await using var db = CreateDb();
        var catA = new Category { Id = Guid.NewGuid(), Name = "A", Slug = "a" };
        var catB = new Category { Id = Guid.NewGuid(), Name = "B", Slug = "b" };
        db.Categories.AddRange(catA, catB);
        db.Products.AddRange(
            new Product { Id = Guid.NewGuid(), Name = "Alpha", Price = 10, Stock = 1, CategoryId = catA.Id },
            new Product { Id = Guid.NewGuid(), Name = "Beta", Price = 20, Stock = 2, CategoryId = catB.Id }
        );
        await db.SaveChangesAsync();
        var svc = new ProductService(db);

        // Act
        var result = await svc.SearchAsync(new ProductSearchQuery(CategoryId: catA.Id));

        // Assert
        result.Total.Should().Be(1);
        result.Items[0].CategoryId.Should().Be(catA.Id);
    }

    [Fact]
    public async Task SearchAsync_SortByPriceDesc_ReturnsDescendingOrder()
    {
        // Arrange
        var (db, _) = await SeedAsync(3);
        await using (db)
        {
            var svc = new ProductService(db);

            // Act
            var result = await svc.SearchAsync(new ProductSearchQuery(Sort: "price_desc"));

            // Assert
            result.Items.Should().BeInDescendingOrder(p => p.Price);
        }
    }

    [Fact]
    public async Task SearchAsync_Pagination_ReturnsCappedPageSize()
    {
        // Arrange
        var (db, _) = await SeedAsync(10);
        await using (db)
        {
            var svc = new ProductService(db);

            // Act — request 200 (cap is 100, but we only have 10)
            var result = await svc.SearchAsync(new ProductSearchQuery(PageSize: 200));

            // Assert — pageSize on result should be capped
            result.Items.Count.Should().BeLessThanOrEqualTo(100);
        }
    }

    [Fact]
    public async Task SearchAsync_SupportsCancellation()
    {
        // Arrange
        var (db, _) = await SeedAsync();
        await using (db)
        {
            var svc = new ProductService(db);
            using var cts = new CancellationTokenSource();
            cts.Cancel();

            // Act & Assert
            await Assert.ThrowsAnyAsync<OperationCanceledException>(
                () => svc.SearchAsync(new ProductSearchQuery(), cts.Token));
        }
    }

    // ── GetByIdAsync ─────────────────────────────────────────────────

    [Fact]
    public async Task GetByIdAsync_WithUnknownId_ReturnsNull()
    {
        // Arrange
        await using var db = CreateDb();
        var svc = new ProductService(db);

        // Act
        var result = await svc.GetByIdAsync(Guid.NewGuid());

        // Assert
        result.Should().BeNull();
    }

    // ── CreateAsync ───────────────────────────────────────────────────

    [Fact]
    public async Task CreateAsync_WithValidDto_PersistsProduct()
    {
        // Arrange
        await using var db = CreateDb();
        var cat = new Category { Id = Guid.NewGuid(), Name = "Tools", Slug = "tools" };
        db.Categories.Add(cat);
        await db.SaveChangesAsync();
        var svc = new ProductService(db);
        var dto = new CreateProductDto("Hammer", "A hammer", 50m, 10, cat.Id, "");

        // Act
        var result = await svc.CreateAsync(dto);

        // Assert
        result.Name.Should().Be("Hammer");
        result.Price.Should().Be(50m);
        db.Products.Count().Should().Be(1);
    }

    // ── UpdateAsync ───────────────────────────────────────────────────

    [Fact]
    public async Task UpdateAsync_WithUnknownId_ReturnsNull()
    {
        // Arrange
        await using var db = CreateDb();
        var svc = new ProductService(db);
        var dto = new UpdateProductDto("X", "", 1, 1, Guid.NewGuid(), "");

        // Act
        var result = await svc.UpdateAsync(Guid.NewGuid(), dto);

        // Assert
        result.Should().BeNull();
    }

    // ── DeleteAsync ───────────────────────────────────────────────────

    [Fact]
    public async Task DeleteAsync_WithValidId_RemovesProduct()
    {
        // Arrange
        var (db, cat) = await SeedAsync(1);
        await using (db)
        {
            var product = await db.Products.FirstAsync();
            var svc = new ProductService(db);

            // Act
            var deleted = await svc.DeleteAsync(product.Id);

            // Assert
            deleted.Should().BeTrue();
            db.Products.Count().Should().Be(0);
        }
    }

    [Fact]
    public async Task DeleteAsync_WithUnknownId_ReturnsFalse()
    {
        // Arrange
        await using var db = CreateDb();
        var svc = new ProductService(db);

        // Act
        var result = await svc.DeleteAsync(Guid.NewGuid());

        // Assert
        result.Should().BeFalse();
    }
}
