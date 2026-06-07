using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ShopApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Carts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Slug = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CartId = table.Column<Guid>(type: "TEXT", nullable: false),
                    CustomerName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    CustomerEmail = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    ShippingAddress = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    Total = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                    Price = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    Stock = table.Column<int>(type: "INTEGER", nullable: false),
                    CategoryId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ImageUrl = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CartItems",
                columns: table => new
                {
                    CartId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ProductId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartItems", x => new { x.CartId, x.ProductId });
                    table.ForeignKey(
                        name: "FK_CartItems_Carts_CartId",
                        column: x => x.CartId,
                        principalTable: "Carts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CartItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name", "Slug" },
                values: new object[,]
                {
                    { new Guid("11111111-0000-0000-0000-000000000001"), "Điện tử", "dien-tu" },
                    { new Guid("11111111-0000-0000-0000-000000000002"), "Thời trang", "thoi-trang" },
                    { new Guid("11111111-0000-0000-0000-000000000003"), "Sách", "sach" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "Description", "ImageUrl", "Name", "Price", "Stock" },
                values: new object[,]
                {
                    { new Guid("22222222-0000-0000-0000-000000000001"), new Guid("11111111-0000-0000-0000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Điện thoại flagship Apple, chip A17 Pro, camera 48MP", "https://placehold.co/400x400?text=iPhone+15", "iPhone 15 Pro Max", 29990000m, 50 },
                    { new Guid("22222222-0000-0000-0000-000000000002"), new Guid("11111111-0000-0000-0000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Điện thoại Android cao cấp, S Pen, camera 200MP", "https://placehold.co/400x400?text=Galaxy+S24", "Samsung Galaxy S24 Ultra", 26990000m, 30 },
                    { new Guid("22222222-0000-0000-0000-000000000003"), new Guid("11111111-0000-0000-0000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Laptop siêu mỏng chip Apple Silicon M3, pin 18h", "https://placehold.co/400x400?text=MacBook+Air", "MacBook Air M3", 32990000m, 20 },
                    { new Guid("22222222-0000-0000-0000-000000000004"), new Guid("11111111-0000-0000-0000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Máy tính bảng màn hình OLED, chip M4 mạnh mẽ", "https://placehold.co/400x400?text=iPad+Pro", "iPad Pro M4 13 inch", 28490000m, 15 },
                    { new Guid("22222222-0000-0000-0000-000000000005"), new Guid("11111111-0000-0000-0000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Tai nghe chống ồn hàng đầu, pin 30h, kết nối multipoint", "https://placehold.co/400x400?text=Sony+WH5", "Sony WH-1000XM5", 6990000m, 40 },
                    { new Guid("22222222-0000-0000-0000-000000000006"), new Guid("11111111-0000-0000-0000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Đồng hồ thông minh, đo sức khỏe toàn diện, GPS", "https://placehold.co/400x400?text=Apple+Watch", "Apple Watch Series 9", 10490000m, 25 },
                    { new Guid("22222222-0000-0000-0000-000000000007"), new Guid("11111111-0000-0000-0000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Laptop cao cấp màn hình OLED 4K, RTX 4060, Intel i9", "https://placehold.co/400x400?text=Dell+XPS", "Dell XPS 15 OLED", 45990000m, 10 },
                    { new Guid("22222222-0000-0000-0000-000000000008"), new Guid("11111111-0000-0000-0000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Áo polo cotton 100%, dáng slim-fit, nhiều màu", "https://placehold.co/400x400?text=Polo+Nam", "Áo Polo Nam Premium", 350000m, 100 },
                    { new Guid("22222222-0000-0000-0000-000000000009"), new Guid("11111111-0000-0000-0000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Quần jeans co giãn 4 chiều, wash stone, form slim", "https://placehold.co/400x400?text=Jeans+Nam", "Quần Jeans Nam Slim", 590000m, 80 },
                    { new Guid("22222222-0000-0000-0000-000000000010"), new Guid("11111111-0000-0000-0000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Đầm voan hoa nhí, cổ V, tay bồng, phong cách Pháp", "https://placehold.co/400x400?text=Dam+Nu", "Đầm Nữ Hoa Nhí", 480000m, 60 },
                    { new Guid("22222222-0000-0000-0000-000000000011"), new Guid("11111111-0000-0000-0000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Áo bomber chất liệu nylon chống gió, phong cách streetwear", "https://placehold.co/400x400?text=Bomber", "Áo Khoác Bomber Unisex", 790000m, 45 },
                    { new Guid("22222222-0000-0000-0000-000000000012"), new Guid("11111111-0000-0000-0000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Giày sneaker da PU, đế EVA êm, phong cách tối giản", "https://placehold.co/400x400?text=Sneaker", "Giày Sneaker Trắng", 890000m, 55 },
                    { new Guid("22222222-0000-0000-0000-000000000013"), new Guid("11111111-0000-0000-0000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Túi tote canvas dày, kích thước A4, nhiều màu pastel", "https://placehold.co/400x400?text=Tote+Bag", "Túi Tote Canvas", 195000m, 120 },
                    { new Guid("22222222-0000-0000-0000-000000000014"), new Guid("11111111-0000-0000-0000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Sách lập trình cho người mới bắt đầu, ví dụ thực tế", "https://placehold.co/400x400?text=Lap+Trinh", "Lập Trình Không Khó", 189000m, 200 },
                    { new Guid("22222222-0000-0000-0000-000000000015"), new Guid("11111111-0000-0000-0000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Cuốn sách kinh điển về viết code sạch của Robert C. Martin", "https://placehold.co/400x400?text=Clean+Code", "Clean Code", 250000m, 150 },
                    { new Guid("22222222-0000-0000-0000-000000000016"), new Guid("11111111-0000-0000-0000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Nghệ thuật đắc nhân tâm — Dale Carnegie, bản dịch mới nhất", "https://placehold.co/400x400?text=Dac+Nhan+Tam", "Đắc Nhân Tâm", 89000m, 300 },
                    { new Guid("22222222-0000-0000-0000-000000000017"), new Guid("11111111-0000-0000-0000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Hướng dẫn phỏng vấn thiết kế hệ thống, tập 1 & 2", "https://placehold.co/400x400?text=System+Design", "System Design Interview", 420000m, 80 },
                    { new Guid("22222222-0000-0000-0000-000000000018"), new Guid("11111111-0000-0000-0000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Tiểu thuyết triết học của Paulo Coelho, bản dịch tiếng Việt", "https://placehold.co/400x400?text=Nha+Gia+Kim", "Nhà Giả Kim", 79000m, 250 },
                    { new Guid("22222222-0000-0000-0000-000000000019"), new Guid("11111111-0000-0000-0000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Thói quen nguyên tử — xây dựng thói quen nhỏ, thay đổi lớn", "https://placehold.co/400x400?text=Atomic+Habits", "Atomic Habits", 130000m, 180 },
                    { new Guid("22222222-0000-0000-0000-000000000020"), new Guid("11111111-0000-0000-0000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "TV OLED 4K 55 inch, 120Hz, tích hợp Google TV, âm thanh Dolby", "https://placehold.co/400x400?text=Samsung+TV", "Samsung 4K OLED 55 inch", 22490000m, 8 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_ProductId",
                table: "CartItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Slug",
                table: "Categories",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CartItems");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Carts");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
