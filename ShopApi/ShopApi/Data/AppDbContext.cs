using Microsoft.EntityFrameworkCore;
using ShopApi.Models;

namespace ShopApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<Product>(e =>
        {
            e.Property(p => p.Name).HasMaxLength(200);
            e.Property(p => p.Price).HasPrecision(18, 2);
            e.Property(p => p.Description).HasMaxLength(2000);
            e.Property(p => p.ImageUrl).HasMaxLength(500);
        });

        builder.Entity<Category>(e =>
        {
            e.Property(c => c.Name).HasMaxLength(100);
            e.Property(c => c.Slug).HasMaxLength(100);
            e.HasIndex(c => c.Slug).IsUnique();
        });

        builder.Entity<CartItem>(e =>
        {
            e.HasKey(ci => new { ci.CartId, ci.ProductId });
            e.Property(ci => ci.UnitPrice).HasPrecision(18, 2);
        });

        builder.Entity<Order>(e =>
        {
            e.Property(o => o.CustomerName).HasMaxLength(200);
            e.Property(o => o.CustomerEmail).HasMaxLength(200);
            e.Property(o => o.ShippingAddress).HasMaxLength(500);
            e.Property(o => o.Total).HasPrecision(18, 2);
            e.Property(o => o.Status).HasMaxLength(50);
        });

        // Seed data
        var catElectronics = new Guid("11111111-0000-0000-0000-000000000001");
        var catClothing    = new Guid("11111111-0000-0000-0000-000000000002");
        var catBooks       = new Guid("11111111-0000-0000-0000-000000000003");

        builder.Entity<Category>().HasData(
            new Category { Id = catElectronics, Name = "Điện tử", Slug = "dien-tu" },
            new Category { Id = catClothing, Name = "Thời trang", Slug = "thoi-trang" },
            new Category { Id = catBooks, Name = "Sách", Slug = "sach" }
        );

        builder.Entity<Product>().HasData(
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000001"), Name = "iPhone 15 Pro Max", Description = "Điện thoại flagship Apple, chip A17 Pro, camera 48MP", Price = 29_990_000m, Stock = 50, CategoryId = catElectronics, ImageUrl = "https://images.unsplash.com/photo-1592750475338-74b7b21085ab?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000002"), Name = "Samsung Galaxy S24 Ultra", Description = "Điện thoại Android cao cấp, S Pen, camera 200MP", Price = 26_990_000m, Stock = 30, CategoryId = catElectronics, ImageUrl = "https://images.unsplash.com/photo-1610945265064-0e34e5519bbf?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000003"), Name = "MacBook Air M3", Description = "Laptop siêu mỏng chip Apple Silicon M3, pin 18h", Price = 32_990_000m, Stock = 20, CategoryId = catElectronics, ImageUrl = "https://images.unsplash.com/photo-1517336714731-489689fd1ca8?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000004"), Name = "iPad Pro M4 13 inch", Description = "Máy tính bảng màn hình OLED, chip M4 mạnh mẽ", Price = 28_490_000m, Stock = 15, CategoryId = catElectronics, ImageUrl = "https://images.unsplash.com/photo-1544244015-0df4b3ffc6b0?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000005"), Name = "Sony WH-1000XM5", Description = "Tai nghe chống ồn hàng đầu, pin 30h, kết nối multipoint", Price = 6_990_000m, Stock = 40, CategoryId = catElectronics, ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000006"), Name = "Apple Watch Series 9", Description = "Đồng hồ thông minh, đo sức khỏe toàn diện, GPS", Price = 10_490_000m, Stock = 25, CategoryId = catElectronics, ImageUrl = "https://images.unsplash.com/photo-1434493789847-2f02dc6ca35d?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000007"), Name = "Dell XPS 15 OLED", Description = "Laptop cao cấp màn hình OLED 4K, RTX 4060, Intel i9", Price = 45_990_000m, Stock = 10, CategoryId = catElectronics, ImageUrl = "https://images.unsplash.com/photo-1496181133206-80ce9b88a853?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000008"), Name = "Áo Polo Nam Premium", Description = "Áo polo cotton 100%, dáng slim-fit, nhiều màu", Price = 350_000m, Stock = 100, CategoryId = catClothing, ImageUrl = "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000009"), Name = "Quần Jeans Nam Slim", Description = "Quần jeans co giãn 4 chiều, wash stone, form slim", Price = 590_000m, Stock = 80, CategoryId = catClothing, ImageUrl = "https://images.unsplash.com/photo-1542272604-787c3835535d?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000010"), Name = "Đầm Nữ Hoa Nhí", Description = "Đầm voan hoa nhí, cổ V, tay bồng, phong cách Pháp", Price = 480_000m, Stock = 60, CategoryId = catClothing, ImageUrl = "https://images.unsplash.com/photo-1515372039744-b8f465fbb5e8?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000011"), Name = "Áo Khoác Bomber Unisex", Description = "Áo bomber chất liệu nylon chống gió, phong cách streetwear", Price = 790_000m, Stock = 45, CategoryId = catClothing, ImageUrl = "https://images.unsplash.com/photo-1578681994506-b8f463449011?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000012"), Name = "Giày Sneaker Trắng", Description = "Giày sneaker da PU, đế EVA êm, phong cách tối giản", Price = 890_000m, Stock = 55, CategoryId = catClothing, ImageUrl = "https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000013"), Name = "Túi Tote Canvas", Description = "Túi tote canvas dày, kích thước A4, nhiều màu pastel", Price = 195_000m, Stock = 120, CategoryId = catClothing, ImageUrl = "https://images.unsplash.com/photo-1553062407-98eeb64c6a62?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000014"), Name = "Lập Trình Không Khó", Description = "Sách lập trình cho người mới bắt đầu, ví dụ thực tế", Price = 189_000m, Stock = 200, CategoryId = catBooks, ImageUrl = "https://images.unsplash.com/photo-1549778399-a8d8d34f3572?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000015"), Name = "Clean Code", Description = "Cuốn sách kinh điển về viết code sạch của Robert C. Martin", Price = 250_000m, Stock = 150, CategoryId = catBooks, ImageUrl = "https://images.unsplash.com/photo-1555066931-4365d14bab8c?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000016"), Name = "Đắc Nhân Tâm", Description = "Nghệ thuật đắc nhân tâm — Dale Carnegie, bản dịch mới nhất", Price = 89_000m, Stock = 300, CategoryId = catBooks, ImageUrl = "https://images.unsplash.com/photo-1512820790803-83ca734da794?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000017"), Name = "System Design Interview", Description = "Hướng dẫn phỏng vấn thiết kế hệ thống, tập 1 & 2", Price = 420_000m, Stock = 80, CategoryId = catBooks, ImageUrl = "https://images.unsplash.com/photo-1481627834876-b7833e8f5570?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000018"), Name = "Nhà Giả Kim", Description = "Tiểu thuyết triết học của Paulo Coelho, bản dịch tiếng Việt", Price = 79_000m, Stock = 250, CategoryId = catBooks, ImageUrl = "https://images.unsplash.com/photo-1544947950-fa07a98d237f?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000019"), Name = "Atomic Habits", Description = "Thói quen nguyên tử — xây dựng thói quen nhỏ, thay đổi lớn", Price = 130_000m, Stock = 180, CategoryId = catBooks, ImageUrl = "https://images.unsplash.com/photo-1507925921958-8a62f3d1a50d?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000020"), Name = "Samsung 4K OLED 55 inch", Description = "TV OLED 4K 55 inch, 120Hz, tích hợp Google TV, âm thanh Dolby", Price = 22_490_000m, Stock = 8, CategoryId = catElectronics, ImageUrl = "https://images.unsplash.com/photo-1593784991095-a205069470b6?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },

            // Electronics – thêm
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000021"), Name = "Google Pixel 9 Pro", Description = "Điện thoại thuần Android, camera AI, chip Tensor G4", Price = 23_990_000m, Stock = 20, CategoryId = catElectronics, ImageUrl = "https://images.unsplash.com/photo-1598327105666-5b89351aff97?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000022"), Name = "ASUS ROG Phone 8", Description = "Điện thoại gaming, Snapdragon 8 Gen 3, màn 165Hz, pin 5500mAh", Price = 21_990_000m, Stock = 15, CategoryId = catElectronics, ImageUrl = "https://images.unsplash.com/photo-1542751371-adc38448a05e?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000023"), Name = "Laptop ASUS ZenBook 14 OLED", Description = "Laptop mỏng nhẹ, màn OLED 2.8K, Intel Ultra 7, pin 75Wh", Price = 24_990_000m, Stock = 18, CategoryId = catElectronics, ImageUrl = "https://images.unsplash.com/photo-1588702547923-7093a6c3ba33?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000024"), Name = "Logitech MX Master 3S", Description = "Chuột không dây ergonomic, cảm biến 8000 DPI, yên tĩnh", Price = 2_190_000m, Stock = 60, CategoryId = catElectronics, ImageUrl = "https://images.unsplash.com/photo-1527814050087-3793815479db?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000025"), Name = "Bàn phím cơ Keychron K8 Pro", Description = "Bàn phím cơ TKL, switch Gateron, kết nối Bluetooth/USB-C", Price = 2_890_000m, Stock = 35, CategoryId = catElectronics, ImageUrl = "https://images.unsplash.com/photo-1587829741301-dc798b83add3?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000026"), Name = "Màn hình LG 27\" 4K IPS", Description = "Màn hình 27 inch 4K IPS, 144Hz, HDR600, USB-C 90W", Price = 9_490_000m, Stock = 12, CategoryId = catElectronics, ImageUrl = "https://images.unsplash.com/photo-1527443224154-c4a3942d3acf?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000027"), Name = "AirPods Pro 2", Description = "Tai nghe true wireless, ANC thế hệ 2, chip H2, sạc MagSafe", Price = 6_290_000m, Stock = 45, CategoryId = catElectronics, ImageUrl = "https://images.unsplash.com/photo-1572536147248-ac59a8abfa4b?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000028"), Name = "Samsung Galaxy Tab S9+", Description = "Máy tính bảng Android 12.4 inch AMOLED, S Pen, DeX mode", Price = 19_990_000m, Stock = 10, CategoryId = catElectronics, ImageUrl = "https://images.unsplash.com/photo-1561154464-59760fa2ea98?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000029"), Name = "GoPro Hero 13 Black", Description = "Camera hành trình 5.3K, chống rung HyperSmooth 7.0, chống nước 10m", Price = 11_990_000m, Stock = 22, CategoryId = catElectronics, ImageUrl = "https://images.unsplash.com/photo-1564466827015-40c516fcc7ce?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000030"), Name = "Ổ cứng SSD Samsung 990 Pro 2TB", Description = "SSD NVMe PCIe 4.0, tốc độ đọc 7450 MB/s, bảo hành 5 năm", Price = 3_490_000m, Stock = 50, CategoryId = catElectronics, ImageUrl = "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },

            // Thời trang – thêm
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000031"), Name = "Áo Thun Oversize Unisex", Description = "Áo thun form rộng cotton 100%, in graphic trendy, unisex", Price = 220_000m, Stock = 150, CategoryId = catClothing, ImageUrl = "https://images.unsplash.com/photo-1523381294911-8d3cead13475?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000032"), Name = "Quần Shorts Chạy Bộ", Description = "Quần short thể thao thoáng khí, chất liệu Dri-FIT, có túi khoá", Price = 290_000m, Stock = 90, CategoryId = catClothing, ImageUrl = "https://images.unsplash.com/photo-1520975916090-3105956dac38?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000033"), Name = "Áo Len Cổ Lọ Nữ", Description = "Áo len dệt kim mịn, cổ lọ, màu trung tính, giữ ấm tốt", Price = 420_000m, Stock = 70, CategoryId = catClothing, ImageUrl = "https://images.unsplash.com/photo-1576566588028-4147f3842f27?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000034"), Name = "Chân Váy Midi Dập Ly", Description = "Chân váy midi dập ly xếp, chất liệu chiffon nhẹ, dễ phối", Price = 350_000m, Stock = 65, CategoryId = catClothing, ImageUrl = "https://picsum.photos/seed/midi-skirt/400/400", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000035"), Name = "Áo Sơ Mi Oxford Nam", Description = "Áo sơ mi Oxford dài tay, regular fit, phù hợp đi làm và dạo phố", Price = 490_000m, Stock = 80, CategoryId = catClothing, ImageUrl = "https://images.unsplash.com/photo-1603252109360-909baaf261ae?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000036"), Name = "Balo Laptop 15.6 inch", Description = "Balo chống nước, ngăn laptop 15.6\", cổng USB sạc, 25L", Price = 690_000m, Stock = 55, CategoryId = catClothing, ImageUrl = "https://images.unsplash.com/photo-1491553895911-0055eca6402d?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000037"), Name = "Mũ Bucket Vải Dù", Description = "Mũ bucket chất dù 2 mặt, chống UV, nhiều màu", Price = 150_000m, Stock = 200, CategoryId = catClothing, ImageUrl = "https://images.unsplash.com/photo-1588850561407-ed78c282e89b?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000038"), Name = "Giày Sandal Da Nữ", Description = "Sandal đế bệt da thật, quai điều chỉnh, thanh lịch", Price = 590_000m, Stock = 45, CategoryId = catClothing, ImageUrl = "https://images.unsplash.com/photo-1543163521-1bf539c55dd2?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000039"), Name = "Ví Da Nam RFID", Description = "Ví da bò thật, chống RFID, gọn nhẹ, nhiều ngăn thẻ", Price = 390_000m, Stock = 100, CategoryId = catClothing, ImageUrl = "https://images.unsplash.com/photo-1548036161-18e851d25c1e?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000040"), Name = "Kính Mát Phân Cực UV400", Description = "Kính mát tròng phân cực, chống tia UV400, gọng titanium", Price = 490_000m, Stock = 60, CategoryId = catClothing, ImageUrl = "https://images.unsplash.com/photo-1509695507497-9cd4b434f527?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },

            // Sách – thêm
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000041"), Name = "The Pragmatic Programmer", Description = "Lập trình viên thực dụng — hành trình từ junior đến master", Price = 380_000m, Stock = 120, CategoryId = catBooks, ImageUrl = "https://images.unsplash.com/photo-1515879218367-8466d910aaa4?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000042"), Name = "Designing Data-Intensive Apps", Description = "Sách gối đầu giường về thiết kế hệ thống dữ liệu lớn", Price = 450_000m, Stock = 90, CategoryId = catBooks, ImageUrl = "https://images.unsplash.com/photo-1558494949-ef010cbdcc31?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000043"), Name = "Tư Duy Nhanh Và Chậm", Description = "Daniel Kahneman — khoa học đằng sau quyết định của con người", Price = 145_000m, Stock = 200, CategoryId = catBooks, ImageUrl = "https://images.unsplash.com/photo-1516534013698-2a65b5a7a4f1?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000044"), Name = "Deep Work – Làm Việc Sâu", Description = "Cal Newport — chiến lược tập trung trong thế giới xao nhãng", Price = 135_000m, Stock = 170, CategoryId = catBooks, ImageUrl = "https://images.unsplash.com/photo-1455390582262-044cdead277a?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000045"), Name = "Khởi Nghiệp Tinh Gọn", Description = "The Lean Startup — Eric Ries, phương pháp build-measure-learn", Price = 120_000m, Stock = 160, CategoryId = catBooks, ImageUrl = "https://images.unsplash.com/photo-1559136555-9303baea8ebd?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000046"), Name = "Refactoring (Martin Fowler)", Description = "Tái cấu trúc code — cải thiện thiết kế phần mềm hiện có", Price = 420_000m, Stock = 75, CategoryId = catBooks, ImageUrl = "https://images.unsplash.com/photo-1526374965328-7f61d4dc18c5?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000047"), Name = "Hoàng Tử Bé", Description = "Le Petit Prince — Antoine de Saint-Exupéry, bìa cứng mạ vàng", Price = 95_000m, Stock = 300, CategoryId = catBooks, ImageUrl = "https://images.unsplash.com/photo-1516979187457-637abb4f9353?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000048"), Name = "Mindset – Tâm Lý Học Thành Công", Description = "Carol Dweck — tư duy phát triển vs tư duy cố định", Price = 110_000m, Stock = 220, CategoryId = catBooks, ImageUrl = "https://images.unsplash.com/photo-1535982330050-f1c2fb79ff78?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000049"), Name = "Zero to One – Từ 0 Đến 1", Description = "Peter Thiel — bí quyết xây dựng startup tạo ra tương lai", Price = 125_000m, Stock = 190, CategoryId = catBooks, ImageUrl = "https://images.unsplash.com/photo-1589829085413-56de8ae18c73?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Product { Id = new Guid("22222222-0000-0000-0000-000000000050"), Name = "Domain-Driven Design (Blue Book)", Description = "Eric Evans — DDD kinh điển, chiến lược và chiến thuật thiết kế phần mềm", Price = 580_000m, Stock = 50, CategoryId = catBooks, ImageUrl = "https://images.unsplash.com/photo-1518770660439-4636190af475?w=400&h=400&fit=crop&auto=format", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );
    }
}
