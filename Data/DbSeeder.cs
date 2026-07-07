using QuanLyDienMay_MVC.Models.Entities;

namespace QuanLyDienMay_MVC.Data
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext db)
        {
            if (db.Users.Any()) return; // đã có dữ liệu

            // ── Users ─────────────────────────────────────────────
            var users = new List<User>
            {
                new() { Name = "Quản Trị Viên",        Email = "admin@dienmay.vn",  PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),  Phone = "0900000001", Role = "admin",    IsActive = true,  CreatedAt = new DateTime(2024,1,1),  Avatar = "Q" },
                new() { Name = "Nguyễn Thị Nhân Viên", Email = "staff@dienmay.vn",  PasswordHash = BCrypt.Net.BCrypt.HashPassword("staff123"),  Phone = "0900000002", Role = "staff",    IsActive = true,  CreatedAt = new DateTime(2024,3,15), Avatar = "N" },
                new() { Name = "Trần Văn Khách",        Email = "khach@gmail.com",   PasswordHash = BCrypt.Net.BCrypt.HashPassword("khach123"),  Phone = "0912345678", Role = "customer", IsActive = true,  CreatedAt = new DateTime(2024,6,10), Avatar = "T" },
                new() { Name = "Lê Thị Mai",            Email = "mai.le@gmail.com",  PasswordHash = BCrypt.Net.BCrypt.HashPassword("mai123"),    Phone = "0987654321", Role = "customer", IsActive = false, CreatedAt = new DateTime(2024,9,20), Avatar = "L" },
            };
            db.Users.AddRange(users);
            db.SaveChanges();

            // ── Products ──────────────────────────────────────────
            var products = new List<Product>
            {
                new() { Name = "iPhone 15 Pro Max 256GB",  Category = "Điện thoại",      Price = 28990000, OriginalPrice = 32990000, Stock = 12, Sku = "IP15PM-256", Description = "Chip A17 Pro, camera 48MP, titanium cao cấp, pin 4422 mAh. Màn hình Super Retina XDR 6.7\".", ImageUrl = "https://images.unsplash.com/photo-1695048133142-1a20484d2569?w=400&h=400&fit=crop&auto=format", IsFeatured = true,  Rating = 4.9, Sold = 318 },
                new() { Name = "MacBook Pro M3 14\"",      Category = "Laptop",           Price = 38990000, OriginalPrice = 42990000, Stock =  8, Sku = "MBP-M3-14",  Description = "Chip Apple M3, RAM 16GB, SSD 512GB, màn hình Liquid Retina XDR 14.2\", pin 18 giờ.", ImageUrl = "https://images.unsplash.com/photo-1517336714731-489689fd1ca8?w=400&h=400&fit=crop&auto=format", IsFeatured = true,  Rating = 4.8, Sold = 142 },
                new() { Name = "Samsung Galaxy S24 Ultra", Category = "Điện thoại",      Price = 32990000, OriginalPrice = null,     Stock = 20, Sku = "SAM-S24U",   Description = "Snapdragon 8 Gen 3, camera 200MP, S Pen tích hợp, màn hình Dynamic AMOLED 2X 6.8\".", ImageUrl = "https://images.unsplash.com/photo-1610945415295-d9bbf067e59c?w=400&h=400&fit=crop&auto=format", IsFeatured = false, Rating = 4.7, Sold = 201 },
                new() { Name = "Samsung QLED 65\" 4K",    Category = "TV",               Price = 22990000, OriginalPrice = 28990000, Stock =  5, Sku = "SAM-QLED65", Description = "Công nghệ QLED, 4K UHD, HDR10+, tần số 144Hz, Smart TV Tizen, âm thanh Dolby Atmos.", ImageUrl = "https://images.unsplash.com/photo-1593359677879-a4bb92f829e1?w=400&h=400&fit=crop&auto=format", IsFeatured = true,  Rating = 4.6, Sold =  67 },
                new() { Name = "LG InstaView 635L",        Category = "Tủ lạnh",         Price = 18990000, OriginalPrice = null,     Stock = 15, Sku = "LG-INS-635", Description = "Dung tích 635L, công nghệ InstaView Door-in-Door, làm đá tự động, tiết kiệm điện Inverter.", ImageUrl = "https://images.unsplash.com/photo-1584568694244-14fbdf83bd30?w=400&h=400&fit=crop&auto=format", IsFeatured = false, Rating = 4.5, Sold =  54 },
                new() { Name = "AirPods Pro 2nd Gen",      Category = "Âm thanh",        Price =  5990000, OriginalPrice =  6990000, Stock = 30, Sku = "APP-PRO2",   Description = "Chống ồn ANC chủ động, Transparency Mode, chip H2, pin 6 giờ + 24 giờ hộp sạc.", ImageUrl = "https://images.unsplash.com/photo-1588423771073-b8903fbb85b5?w=400&h=400&fit=crop&auto=format", IsFeatured = true,  Rating = 4.8, Sold = 412 },
                new() { Name = "iPad Pro M4 13\"",         Category = "Máy tính bảng",   Price = 31990000, OriginalPrice = null,     Stock =  3, Sku = "IPD-M4-13",  Description = "Chip Apple M4, màn hình OLED tandem 13\", RAM 16GB, Face ID, hỗ trợ Apple Pencil Pro.", ImageUrl = "https://images.unsplash.com/photo-1544244015-0df4b3ffc6b0?w=400&h=400&fit=crop&auto=format", IsFeatured = false, Rating = 4.9, Sold =  76 },
                new() { Name = "Dell XPS 15 OLED",         Category = "Laptop",           Price = 41990000, OriginalPrice = null,     Stock =  6, Sku = "DEL-XPS15",  Description = "Core i9-13900H, RAM 32GB, SSD 1TB, màn hình OLED 15.6\" 3.5K, card RTX 4060.", ImageUrl = "https://images.unsplash.com/photo-1593642632559-0c6d3fc62b89?w=400&h=400&fit=crop&auto=format", IsFeatured = false, Rating = 4.7, Sold =  89 },
            };
            db.Products.AddRange(products);
            db.SaveChanges();

            // ── Orders ────────────────────────────────────────────
            var p = products.ToArray();
            var orders = new List<Order>
            {
                new() { Id = "DH-001", CustomerName = "Trần Văn Khách",    Phone = "0912345678", Address = "123 Lê Lợi, Q.1, TP.HCM",          Total = 28990000, Status = "done",      OrderDate = new DateTime(2024,12,15), UserId = users[2].Id },
                new() { Id = "DH-002", CustomerName = "Nguyễn Văn Minh",   Phone = "0987654321", Address = "45 Trần Hưng Đạo, HK, HN",          Total = 38990000, Status = "shipping",  OrderDate = new DateTime(2024,12,15) },
                new() { Id = "DH-003", CustomerName = "Phạm Quốc Hùng",    Phone = "0963111222", Address = "88 Nguyễn Huệ, Q.1, TP.HCM",        Total = 34970000, Status = "confirmed", OrderDate = new DateTime(2024,12,14) },
                new() { Id = "DH-004", CustomerName = "Trần Văn Khách",    Phone = "0912345678", Address = "123 Lê Lợi, Q.1, TP.HCM",          Total =  5990000, Status = "pending",   OrderDate = new DateTime(2024,12,14), UserId = users[2].Id },
            };
            db.Orders.AddRange(orders);
            db.SaveChanges();

            // ── OrderItems ────────────────────────────────────────
            db.OrderItems.AddRange(
                new OrderItem { OrderId = "DH-001", ProductId = p[0].Id, Quantity = 1, UnitPrice = p[0].Price },
                new OrderItem { OrderId = "DH-002", ProductId = p[1].Id, Quantity = 1, UnitPrice = p[1].Price },
                new OrderItem { OrderId = "DH-003", ProductId = p[3].Id, Quantity = 1, UnitPrice = p[3].Price },
                new OrderItem { OrderId = "DH-003", ProductId = p[5].Id, Quantity = 2, UnitPrice = p[5].Price },
                new OrderItem { OrderId = "DH-004", ProductId = p[5].Id, Quantity = 1, UnitPrice = p[5].Price }
            );
            db.SaveChanges();
        }
    }
}
