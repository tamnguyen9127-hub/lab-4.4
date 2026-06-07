using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ShopApi.Migrations
{
    /// <inheritdoc />
    public partial class AddMoreSeedProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "Description", "ImageUrl", "Name", "Price", "Stock" },
                values: new object[,]
                {
                    { new Guid("22222222-0000-0000-0000-000000000021"), new Guid("11111111-0000-0000-0000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Điện thoại thuần Android, camera AI, chip Tensor G4", "https://placehold.co/400x400?text=Pixel+9", "Google Pixel 9 Pro", 23990000m, 20 },
                    { new Guid("22222222-0000-0000-0000-000000000022"), new Guid("11111111-0000-0000-0000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Điện thoại gaming, Snapdragon 8 Gen 3, màn 165Hz, pin 5500mAh", "https://placehold.co/400x400?text=ROG+Phone", "ASUS ROG Phone 8", 21990000m, 15 },
                    { new Guid("22222222-0000-0000-0000-000000000023"), new Guid("11111111-0000-0000-0000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Laptop mỏng nhẹ, màn OLED 2.8K, Intel Ultra 7, pin 75Wh", "https://placehold.co/400x400?text=ZenBook+14", "Laptop ASUS ZenBook 14 OLED", 24990000m, 18 },
                    { new Guid("22222222-0000-0000-0000-000000000024"), new Guid("11111111-0000-0000-0000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Chuột không dây ergonomic, cảm biến 8000 DPI, yên tĩnh", "https://placehold.co/400x400?text=MX+Master", "Logitech MX Master 3S", 2190000m, 60 },
                    { new Guid("22222222-0000-0000-0000-000000000025"), new Guid("11111111-0000-0000-0000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Bàn phím cơ TKL, switch Gateron, kết nối Bluetooth/USB-C", "https://placehold.co/400x400?text=Keychron+K8", "Bàn phím cơ Keychron K8 Pro", 2890000m, 35 },
                    { new Guid("22222222-0000-0000-0000-000000000026"), new Guid("11111111-0000-0000-0000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Màn hình 27 inch 4K IPS, 144Hz, HDR600, USB-C 90W", "https://placehold.co/400x400?text=LG+27+4K", "Màn hình LG 27\" 4K IPS", 9490000m, 12 },
                    { new Guid("22222222-0000-0000-0000-000000000027"), new Guid("11111111-0000-0000-0000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Tai nghe true wireless, ANC thế hệ 2, chip H2, sạc MagSafe", "https://placehold.co/400x400?text=AirPods+Pro", "AirPods Pro 2", 6290000m, 45 },
                    { new Guid("22222222-0000-0000-0000-000000000028"), new Guid("11111111-0000-0000-0000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Máy tính bảng Android 12.4 inch AMOLED, S Pen, DeX mode", "https://placehold.co/400x400?text=Tab+S9+", "Samsung Galaxy Tab S9+", 19990000m, 10 },
                    { new Guid("22222222-0000-0000-0000-000000000029"), new Guid("11111111-0000-0000-0000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Camera hành trình 5.3K, chống rung HyperSmooth 7.0, chống nước 10m", "https://placehold.co/400x400?text=GoPro+13", "GoPro Hero 13 Black", 11990000m, 22 },
                    { new Guid("22222222-0000-0000-0000-000000000030"), new Guid("11111111-0000-0000-0000-000000000001"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "SSD NVMe PCIe 4.0, tốc độ đọc 7450 MB/s, bảo hành 5 năm", "https://placehold.co/400x400?text=SSD+990+Pro", "Ổ cứng SSD Samsung 990 Pro 2TB", 3490000m, 50 },
                    { new Guid("22222222-0000-0000-0000-000000000031"), new Guid("11111111-0000-0000-0000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Áo thun form rộng cotton 100%, in graphic trendy, unisex", "https://placehold.co/400x400?text=Oversize+Tee", "Áo Thun Oversize Unisex", 220000m, 150 },
                    { new Guid("22222222-0000-0000-0000-000000000032"), new Guid("11111111-0000-0000-0000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Quần short thể thao thoáng khí, chất liệu Dri-FIT, có túi khoá", "https://placehold.co/400x400?text=Shorts+Chay+Bo", "Quần Shorts Chạy Bộ", 290000m, 90 },
                    { new Guid("22222222-0000-0000-0000-000000000033"), new Guid("11111111-0000-0000-0000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Áo len dệt kim mịn, cổ lọ, màu trung tính, giữ ấm tốt", "https://placehold.co/400x400?text=Ao+Len+Co+Lo", "Áo Len Cổ Lọ Nữ", 420000m, 70 },
                    { new Guid("22222222-0000-0000-0000-000000000034"), new Guid("11111111-0000-0000-0000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Chân váy midi dập ly xếp, chất liệu chiffon nhẹ, dễ phối", "https://placehold.co/400x400?text=Chan+Vay+Midi", "Chân Váy Midi Dập Ly", 350000m, 65 },
                    { new Guid("22222222-0000-0000-0000-000000000035"), new Guid("11111111-0000-0000-0000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Áo sơ mi Oxford dài tay, regular fit, phù hợp đi làm và dạo phố", "https://placehold.co/400x400?text=So+Mi+Oxford", "Áo Sơ Mi Oxford Nam", 490000m, 80 },
                    { new Guid("22222222-0000-0000-0000-000000000036"), new Guid("11111111-0000-0000-0000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Balo chống nước, ngăn laptop 15.6\", cổng USB sạc, 25L", "https://placehold.co/400x400?text=Balo+Laptop", "Balo Laptop 15.6 inch", 690000m, 55 },
                    { new Guid("22222222-0000-0000-0000-000000000037"), new Guid("11111111-0000-0000-0000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Mũ bucket chất dù 2 mặt, chống UV, nhiều màu", "https://placehold.co/400x400?text=Mu+Bucket", "Mũ Bucket Vải Dù", 150000m, 200 },
                    { new Guid("22222222-0000-0000-0000-000000000038"), new Guid("11111111-0000-0000-0000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Sandal đế bệt da thật, quai điều chỉnh, thanh lịch", "https://placehold.co/400x400?text=Sandal+Da", "Giày Sandal Da Nữ", 590000m, 45 },
                    { new Guid("22222222-0000-0000-0000-000000000039"), new Guid("11111111-0000-0000-0000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Ví da bò thật, chống RFID, gọn nhẹ, nhiều ngăn thẻ", "https://placehold.co/400x400?text=Vi+Da+Nam", "Ví Da Nam RFID", 390000m, 100 },
                    { new Guid("22222222-0000-0000-0000-000000000040"), new Guid("11111111-0000-0000-0000-000000000002"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Kính mát tròng phân cực, chống tia UV400, gọng titanium", "https://placehold.co/400x400?text=Kinh+Mat", "Kính Mát Phân Cực UV400", 490000m, 60 },
                    { new Guid("22222222-0000-0000-0000-000000000041"), new Guid("11111111-0000-0000-0000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Lập trình viên thực dụng — hành trình từ junior đến master", "https://placehold.co/400x400?text=Pragmatic+Prog", "The Pragmatic Programmer", 380000m, 120 },
                    { new Guid("22222222-0000-0000-0000-000000000042"), new Guid("11111111-0000-0000-0000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Sách gối đầu giường về thiết kế hệ thống dữ liệu lớn", "https://placehold.co/400x400?text=DDIA", "Designing Data-Intensive Apps", 450000m, 90 },
                    { new Guid("22222222-0000-0000-0000-000000000043"), new Guid("11111111-0000-0000-0000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Daniel Kahneman — khoa học đằng sau quyết định của con người", "https://placehold.co/400x400?text=Tu+Duy+Nhanh", "Tư Duy Nhanh Và Chậm", 145000m, 200 },
                    { new Guid("22222222-0000-0000-0000-000000000044"), new Guid("11111111-0000-0000-0000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Cal Newport — chiến lược tập trung trong thế giới xao nhãng", "https://placehold.co/400x400?text=Deep+Work", "Deep Work – Làm Việc Sâu", 135000m, 170 },
                    { new Guid("22222222-0000-0000-0000-000000000045"), new Guid("11111111-0000-0000-0000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "The Lean Startup — Eric Ries, phương pháp build-measure-learn", "https://placehold.co/400x400?text=Lean+Startup", "Khởi Nghiệp Tinh Gọn", 120000m, 160 },
                    { new Guid("22222222-0000-0000-0000-000000000046"), new Guid("11111111-0000-0000-0000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Tái cấu trúc code — cải thiện thiết kế phần mềm hiện có", "https://placehold.co/400x400?text=Refactoring", "Refactoring (Martin Fowler)", 420000m, 75 },
                    { new Guid("22222222-0000-0000-0000-000000000047"), new Guid("11111111-0000-0000-0000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Le Petit Prince — Antoine de Saint-Exupéry, bìa cứng mạ vàng", "https://placehold.co/400x400?text=Hoang+Tu+Be", "Hoàng Tử Bé", 95000m, 300 },
                    { new Guid("22222222-0000-0000-0000-000000000048"), new Guid("11111111-0000-0000-0000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Carol Dweck — tư duy phát triển vs tư duy cố định", "https://placehold.co/400x400?text=Mindset", "Mindset – Tâm Lý Học Thành Công", 110000m, 220 },
                    { new Guid("22222222-0000-0000-0000-000000000049"), new Guid("11111111-0000-0000-0000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Peter Thiel — bí quyết xây dựng startup tạo ra tương lai", "https://placehold.co/400x400?text=Zero+to+One", "Zero to One – Từ 0 Đến 1", 125000m, 190 },
                    { new Guid("22222222-0000-0000-0000-000000000050"), new Guid("11111111-0000-0000-0000-000000000003"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Eric Evans — DDD kinh điển, chiến lược và chiến thuật thiết kế phần mềm", "https://placehold.co/400x400?text=DDD+Blue+Book", "Domain-Driven Design (Blue Book)", 580000m, 50 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("22222222-0000-0000-0000-000000000021"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("22222222-0000-0000-0000-000000000022"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("22222222-0000-0000-0000-000000000023"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("22222222-0000-0000-0000-000000000024"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("22222222-0000-0000-0000-000000000025"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("22222222-0000-0000-0000-000000000026"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("22222222-0000-0000-0000-000000000027"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("22222222-0000-0000-0000-000000000028"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("22222222-0000-0000-0000-000000000029"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("22222222-0000-0000-0000-000000000030"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("22222222-0000-0000-0000-000000000031"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("22222222-0000-0000-0000-000000000032"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("22222222-0000-0000-0000-000000000033"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("22222222-0000-0000-0000-000000000034"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("22222222-0000-0000-0000-000000000035"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("22222222-0000-0000-0000-000000000036"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("22222222-0000-0000-0000-000000000037"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("22222222-0000-0000-0000-000000000038"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("22222222-0000-0000-0000-000000000039"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("22222222-0000-0000-0000-000000000040"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("22222222-0000-0000-0000-000000000041"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("22222222-0000-0000-0000-000000000042"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("22222222-0000-0000-0000-000000000043"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("22222222-0000-0000-0000-000000000044"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("22222222-0000-0000-0000-000000000045"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("22222222-0000-0000-0000-000000000046"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("22222222-0000-0000-0000-000000000047"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("22222222-0000-0000-0000-000000000048"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("22222222-0000-0000-0000-000000000049"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("22222222-0000-0000-0000-000000000050"));
        }
    }
}
