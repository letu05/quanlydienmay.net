using QuanLyDienMay_MVC.Models.Entities;

namespace QuanLyDienMay_MVC.Data
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext db)
        {
            if (db.Users.Any()) return; // đã có dữ liệu

            // ── Users ─────────────────────────────────────────────────
            var users = new List<User>
            {
                new() { Name = "Quản Trị Viên",        Email = "admin@dienmay.vn",  PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),  Phone = "0900000001", Role = "admin",    IsActive = true,  CreatedAt = new DateTime(2024,1,1),  Avatar = "Q" },
                new() { Name = "Nguyễn Thị Nhân Viên", Email = "staff@dienmay.vn",  PasswordHash = BCrypt.Net.BCrypt.HashPassword("staff123"),  Phone = "0900000002", Role = "staff",    IsActive = true,  CreatedAt = new DateTime(2024,3,15), Avatar = "N" },
                new() { Name = "Trần Văn Khách",        Email = "khach@gmail.com",   PasswordHash = BCrypt.Net.BCrypt.HashPassword("khach123"),  Phone = "0912345678", Role = "customer", IsActive = true,  CreatedAt = new DateTime(2024,6,10), Avatar = "T" },
                new() { Name = "Lê Thị Mai",            Email = "mai.le@gmail.com",  PasswordHash = BCrypt.Net.BCrypt.HashPassword("mai123"),    Phone = "0987654321", Role = "customer", IsActive = false, CreatedAt = new DateTime(2024,9,20), Avatar = "L" },
            };
            db.Users.AddRange(users);
            db.SaveChanges();

            // ── Categories ────────────────────────────────────────────
            var categories = new List<Category>
            {
                // Danh mục gốc
                new() { Name = "Điện thoại",      Slug = "dien-thoai",     Icon = "📱", ImageUrl = "https://images.unsplash.com/photo-1511707171634-5f897ff02aa9?w=200&h=200&fit=crop", DisplayOrder = 1, IsActive = true },
                new() { Name = "Laptop",           Slug = "laptop",         Icon = "💻", ImageUrl = "https://images.unsplash.com/photo-1496181133206-80ce9b88a853?w=200&h=200&fit=crop", DisplayOrder = 2, IsActive = true },
                new() { Name = "TV",               Slug = "tivi",           Icon = "📺", ImageUrl = "https://images.unsplash.com/photo-1593359677879-a4bb92f829e1?w=200&h=200&fit=crop", DisplayOrder = 3, IsActive = true },
                new() { Name = "Tủ lạnh",          Slug = "tu-lanh",        Icon = "🧊", ImageUrl = "https://images.unsplash.com/photo-1584568694244-14fbdf83bd30?w=200&h=200&fit=crop", DisplayOrder = 4, IsActive = true },
                new() { Name = "Điều hòa",         Slug = "dieu-hoa",       Icon = "❄️", ImageUrl = "https://images.unsplash.com/photo-1585771724684-38269d6639fd?w=200&h=200&fit=crop", DisplayOrder = 5, IsActive = true },
                new() { Name = "Máy giặt",         Slug = "may-giat",       Icon = "🫧", ImageUrl = "https://images.unsplash.com/photo-1626806787461-102c1bfaaea1?w=200&h=200&fit=crop", DisplayOrder = 6, IsActive = true },
                new() { Name = "Âm thanh",         Slug = "am-thanh",       Icon = "🎧", ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=200&h=200&fit=crop", DisplayOrder = 7, IsActive = true },
                new() { Name = "Máy tính bảng",    Slug = "may-tinh-bang",  Icon = "📟", ImageUrl = "https://images.unsplash.com/photo-1544244015-0df4b3ffc6b0?w=200&h=200&fit=crop", DisplayOrder = 8, IsActive = true },
                new() { Name = "Phụ kiện",         Slug = "phu-kien",       Icon = "🔌", ImageUrl = "https://images.unsplash.com/photo-1625895197185-efcec01cffe0?w=200&h=200&fit=crop", DisplayOrder = 9, IsActive = true },
            };
            db.Categories.AddRange(categories);
            db.SaveChanges();

            // Danh mục con – Điện thoại
            var subCategories = new List<Category>
            {
                new() { Name = "iPhone",        Slug = "iphone",         Icon = "", ParentId = categories[0].Id, DisplayOrder = 1 },
                new() { Name = "Samsung",       Slug = "samsung-phone",  Icon = "", ParentId = categories[0].Id, DisplayOrder = 2 },
                new() { Name = "Điện thoại khác", Slug = "dien-thoai-khac", Icon = "", ParentId = categories[0].Id, DisplayOrder = 3 },
                // Laptop con
                new() { Name = "MacBook",       Slug = "macbook",        Icon = "", ParentId = categories[1].Id, DisplayOrder = 1 },
                new() { Name = "Laptop Gaming", Slug = "laptop-gaming",  Icon = "", ParentId = categories[1].Id, DisplayOrder = 2 },
            };
            db.Categories.AddRange(subCategories);
            db.SaveChanges();

            // ── Brands ────────────────────────────────────────────────
            var brands = new List<Brand>
            {
                new() { Name = "Apple",     Slug = "apple",     LogoUrl = "https://upload.wikimedia.org/wikipedia/commons/f/fa/Apple_logo_black.svg", Country = "Mỹ",       IsActive = true },
                new() { Name = "Samsung",   Slug = "samsung",   LogoUrl = "https://upload.wikimedia.org/wikipedia/commons/2/24/Samsung_Logo.svg",      Country = "Hàn Quốc", IsActive = true },
                new() { Name = "LG",        Slug = "lg",        LogoUrl = "https://upload.wikimedia.org/wikipedia/commons/2/20/LG_symbol.svg",          Country = "Hàn Quốc", IsActive = true },
                new() { Name = "Sony",      Slug = "sony",      LogoUrl = "https://upload.wikimedia.org/wikipedia/commons/c/ca/Sony_logo.svg",          Country = "Nhật",     IsActive = true },
                new() { Name = "Dell",      Slug = "dell",      LogoUrl = "https://upload.wikimedia.org/wikipedia/commons/1/18/Dell_logo_2016.svg",     Country = "Mỹ",       IsActive = true },
                new() { Name = "Panasonic", Slug = "panasonic", LogoUrl = "https://upload.wikimedia.org/wikipedia/commons/1/18/Panasonic_logo.svg",     Country = "Nhật",     IsActive = true },
                new() { Name = "Xiaomi",    Slug = "xiaomi",    LogoUrl = "https://upload.wikimedia.org/wikipedia/commons/2/29/Xiaomi_logo.svg",        Country = "Trung Quốc", IsActive = true },
            };
            db.Brands.AddRange(brands);
            db.SaveChanges();

            // ── Products ──────────────────────────────────────────────
            var products = new List<Product>
            {
                new() { Name = "iPhone 15 Pro Max 256GB",  Category = "Điện thoại",    CategoryId = categories[0].Id, BrandId = brands[0].Id, Price = 28990000, OriginalPrice = 32990000, Stock = 12, Sku = "IP15PM-256", Description = "Chip A17 Pro, camera 48MP, titanium cao cấp, pin 4422 mAh. Màn hình Super Retina XDR 6.7\".", ImageUrl = "https://images.unsplash.com/photo-1695048133142-1a20484d2569?w=400&h=400&fit=crop&auto=format", IsFeatured = true,  Rating = 4.9, Sold = 318 },
                new() { Name = "MacBook Pro M3 14\"",      Category = "Laptop",         CategoryId = categories[1].Id, BrandId = brands[0].Id, Price = 38990000, OriginalPrice = 42990000, Stock =  8, Sku = "MBP-M3-14",  Description = "Chip Apple M3, RAM 16GB, SSD 512GB, màn hình Liquid Retina XDR 14.2\", pin 18 giờ.",  ImageUrl = "https://images.unsplash.com/photo-1517336714731-489689fd1ca8?w=400&h=400&fit=crop&auto=format", IsFeatured = true,  Rating = 4.8, Sold = 142 },
                new() { Name = "Samsung Galaxy S24 Ultra", Category = "Điện thoại",    CategoryId = categories[0].Id, BrandId = brands[1].Id, Price = 32990000, OriginalPrice = null,     Stock = 20, Sku = "SAM-S24U",   Description = "Snapdragon 8 Gen 3, camera 200MP, S Pen tích hợp, màn hình Dynamic AMOLED 2X 6.8\".", ImageUrl = "https://images.unsplash.com/photo-1610945415295-d9bbf067e59c?w=400&h=400&fit=crop&auto=format", IsFeatured = false, Rating = 4.7, Sold = 201 },
                new() { Name = "Samsung QLED 65\" 4K",    Category = "TV",             CategoryId = categories[2].Id, BrandId = brands[1].Id, Price = 22990000, OriginalPrice = 28990000, Stock =  5, Sku = "SAM-QLED65", Description = "Công nghệ QLED, 4K UHD, HDR10+, tần số 144Hz, Smart TV Tizen, âm thanh Dolby Atmos.", ImageUrl = "https://images.unsplash.com/photo-1593359677879-a4bb92f829e1?w=400&h=400&fit=crop&auto=format", IsFeatured = true,  Rating = 4.6, Sold =  67 },
                new() { Name = "LG InstaView 635L",        Category = "Tủ lạnh",       CategoryId = categories[3].Id, BrandId = brands[2].Id, Price = 18990000, OriginalPrice = null,     Stock = 15, Sku = "LG-INS-635", Description = "Dung tích 635L, công nghệ InstaView Door-in-Door, làm đá tự động, tiết kiệm điện Inverter.", ImageUrl = "https://images.unsplash.com/photo-1584568694244-14fbdf83bd30?w=400&h=400&fit=crop&auto=format", IsFeatured = false, Rating = 4.5, Sold =  54 },
                new() { Name = "AirPods Pro 2nd Gen",      Category = "Âm thanh",      CategoryId = categories[6].Id, BrandId = brands[0].Id, Price =  5990000, OriginalPrice =  6990000, Stock = 30, Sku = "APP-PRO2",   Description = "Chống ồn ANC chủ động, Transparency Mode, chip H2, pin 6 giờ + 24 giờ hộp sạc.", ImageUrl = "https://images.unsplash.com/photo-1588423771073-b8903fbb85b5?w=400&h=400&fit=crop&auto=format", IsFeatured = true,  Rating = 4.8, Sold = 412 },
                new() { Name = "iPad Pro M4 13\"",         Category = "Máy tính bảng", CategoryId = categories[7].Id, BrandId = brands[0].Id, Price = 31990000, OriginalPrice = null,     Stock =  3, Sku = "IPD-M4-13",  Description = "Chip Apple M4, màn hình OLED tandem 13\", RAM 16GB, Face ID, hỗ trợ Apple Pencil Pro.", ImageUrl = "https://images.unsplash.com/photo-1544244015-0df4b3ffc6b0?w=400&h=400&fit=crop&auto=format", IsFeatured = false, Rating = 4.9, Sold =  76 },
                new() { Name = "Dell XPS 15 OLED",         Category = "Laptop",         CategoryId = categories[1].Id, BrandId = brands[4].Id, Price = 41990000, OriginalPrice = null,     Stock =  6, Sku = "DEL-XPS15",  Description = "Core i9-13900H, RAM 32GB, SSD 1TB, màn hình OLED 15.6\" 3.5K, card RTX 4060.",       ImageUrl = "https://images.unsplash.com/photo-1593642632559-0c6d3fc62b89?w=400&h=400&fit=crop&auto=format", IsFeatured = false, Rating = 4.7, Sold =  89 },
            };
            db.Products.AddRange(products);
            db.SaveChanges();

            // ── Promotions ────────────────────────────────────────────
            var now = DateTime.Now;
            db.Promotions.AddRange(
                new Promotion
                {
                    Code = "DIENMAY10",
                    Description = "Giảm 10% toàn bộ đơn hàng (tối đa 500.000đ)",
                    DiscountType = "percent",
                    DiscountValue = 10,
                    MinOrderValue = 1_000_000,
                    MaxDiscount = 500_000,
                    StartDate = new DateTime(2024, 1, 1),
                    EndDate = new DateTime(2025, 12, 31),
                    UsageLimit = 500,
                    UsedCount = 127,
                    IsActive = true
                },
                new Promotion
                {
                    Code = "GIAM200K",
                    Description = "Giảm ngay 200.000đ cho đơn từ 5 triệu",
                    DiscountType = "fixed",
                    DiscountValue = 200_000,
                    MinOrderValue = 5_000_000,
                    MaxDiscount = null,
                    StartDate = new DateTime(2024, 6, 1),
                    EndDate = new DateTime(2025, 6, 30),
                    UsageLimit = 200,
                    UsedCount = 88,
                    IsActive = true
                },
                new Promotion
                {
                    Code = "TETNGUYENDAN",
                    Description = "Siêu sale Tết – Giảm 15% tối đa 1.000.000đ",
                    DiscountType = "percent",
                    DiscountValue = 15,
                    MinOrderValue = 2_000_000,
                    MaxDiscount = 1_000_000,
                    StartDate = new DateTime(2025, 1, 15),
                    EndDate = new DateTime(2025, 2, 10),
                    UsageLimit = 1000,
                    UsedCount = 0,
                    IsActive = true
                }
            );
            db.SaveChanges();

            // ── Địa chỉ giao hàng ─────────────────────────────────────
            db.ShippingAddresses.AddRange(
                new ShippingAddress
                {
                    UserId = users[2].Id,
                    ReceiverName = "Trần Văn Khách",
                    Phone = "0912345678",
                    Province = "TP. Hồ Chí Minh",
                    District = "Quận 1",
                    Ward = "Phường Bến Nghé",
                    StreetAddress = "123 Lê Lợi",
                    IsDefault = true
                },
                new ShippingAddress
                {
                    UserId = users[2].Id,
                    ReceiverName = "Trần Văn Khách (Cơ quan)",
                    Phone = "0912345678",
                    Province = "TP. Hồ Chí Minh",
                    District = "Quận 3",
                    Ward = "Phường Võ Thị Sáu",
                    StreetAddress = "45 Điện Biên Phủ, Tầng 5",
                    IsDefault = false
                }
            );
            db.SaveChanges();

            // ── Orders ────────────────────────────────────────────────
            var p = products.ToArray();
            var orders = new List<Order>
            {
                new() { Id = "DH-001", CustomerName = "Trần Văn Khách",    Phone = "0912345678", Address = "123 Lê Lợi, Q.1, TP.HCM",          Total = 28990000, DiscountAmount = 0,       Status = "done",      PaymentMethod = "cod",      OrderDate = new DateTime(2024,12,15), UserId = users[2].Id },
                new() { Id = "DH-002", CustomerName = "Nguyễn Văn Minh",   Phone = "0987654321", Address = "45 Trần Hưng Đạo, HK, HN",          Total = 38990000, DiscountAmount = 0,       Status = "shipping",  PaymentMethod = "transfer", OrderDate = new DateTime(2024,12,15) },
                new() { Id = "DH-003", CustomerName = "Phạm Quốc Hùng",    Phone = "0963111222", Address = "88 Nguyễn Huệ, Q.1, TP.HCM",        Total = 34770000, DiscountAmount = 200_000, Status = "confirmed", PaymentMethod = "momo",     PromotionCode = "GIAM200K", OrderDate = new DateTime(2024,12,14), Note = "Giao giờ hành chính" },
                new() { Id = "DH-004", CustomerName = "Trần Văn Khách",    Phone = "0912345678", Address = "123 Lê Lợi, Q.1, TP.HCM",          Total =  5990000, DiscountAmount = 0,       Status = "pending",   PaymentMethod = "cod",      OrderDate = new DateTime(2024,12,14), UserId = users[2].Id },
            };
            db.Orders.AddRange(orders);
            db.SaveChanges();

            // ── OrderItems ────────────────────────────────────────────
            db.OrderItems.AddRange(
                new OrderItem { OrderId = "DH-001", ProductId = p[0].Id, Quantity = 1, UnitPrice = p[0].Price },
                new OrderItem { OrderId = "DH-002", ProductId = p[1].Id, Quantity = 1, UnitPrice = p[1].Price },
                new OrderItem { OrderId = "DH-003", ProductId = p[3].Id, Quantity = 1, UnitPrice = p[3].Price },
                new OrderItem { OrderId = "DH-003", ProductId = p[5].Id, Quantity = 2, UnitPrice = p[5].Price },
                new OrderItem { OrderId = "DH-004", ProductId = p[5].Id, Quantity = 1, UnitPrice = p[5].Price }
            );
            db.SaveChanges();

            // ── ProductReviews ────────────────────────────────────────
            db.ProductReviews.AddRange(
                new ProductReview { ProductId = p[0].Id, UserId = users[2].Id, ReviewerName = "Trần Văn Khách", Rating = 5, Comment = "Sản phẩm tuyệt vời, camera chụp đẹp xuất sắc, máy mượt mà không lag. Đóng gói cẩn thận, giao hàng nhanh!", IsApproved = true, CreatedAt = new DateTime(2024,12,16) },
                new ProductReview { ProductId = p[0].Id, UserId = null,         ReviewerName = "Nguyễn Hoàng",   Rating = 4, Comment = "Máy đẹp, nhưng giá hơi cao so với Android cùng tầm. Pin dùng được khoảng 1 ngày.", IsApproved = true, CreatedAt = new DateTime(2024,12,20) },
                new ProductReview { ProductId = p[1].Id, UserId = null,         ReviewerName = "Lê Minh Tuấn",   Rating = 5, Comment = "MacBook M3 quá mạnh, render video 4K cực nhanh. Nhiệt độ mát, không ồn. Rất hài lòng!", IsApproved = true, CreatedAt = new DateTime(2024,12,18) },
                new ProductReview { ProductId = p[5].Id, UserId = users[2].Id, ReviewerName = "Trần Văn Khách", Rating = 5, Comment = "AirPods Pro 2 chống ồn cực tốt, âm thanh hay, kết nối ổn định. Mua lần 2 rồi vẫn không thất vọng.", IsApproved = true, CreatedAt = new DateTime(2024,12,20) },
                new ProductReview { ProductId = p[3].Id, UserId = null,         ReviewerName = "Phạm Thị Hoa",   Rating = 4, Comment = "TV QLED màu sắc đẹp, hình ảnh sắc nét. Smart TV dễ dùng. Tuy nhiên loa không hay bằng mong đợi.", IsApproved = false, CreatedAt = new DateTime(2024,12,15) }
            );
            db.SaveChanges();

            // ── Wishlist ──────────────────────────────────────────────
            db.Wishlists.AddRange(
                new Wishlist { UserId = users[2].Id, ProductId = p[1].Id, AddedAt = new DateTime(2024,12,10) },
                new Wishlist { UserId = users[2].Id, ProductId = p[6].Id, AddedAt = new DateTime(2024,12,11) },
                new Wishlist { UserId = users[3].Id, ProductId = p[0].Id, AddedAt = new DateTime(2024,12,12) },
                new Wishlist { UserId = users[3].Id, ProductId = p[5].Id, AddedAt = new DateTime(2024,12,13) }
            );
            db.SaveChanges();
        }
    }
}
