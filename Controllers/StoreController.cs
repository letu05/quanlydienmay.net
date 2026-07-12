using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyDienMay_MVC.Data;
using QuanLyDienMay_MVC.Models.Entities;
using QuanLyDienMay_MVC.Models.ViewModels;
using System.Security.Claims;
using System.Text.Json;

namespace QuanLyDienMay_MVC.Controllers
{
    [Authorize]
    public class StoreController : Controller
    {
        private readonly AppDbContext _db;
        private const string CartKey = "Cart";

        public StoreController(AppDbContext db) { _db = db; }

        // ── Cart helpers ──────────────────────────────────────────────

        private List<OrderItemViewModel> GetCart()
        {
            var json = HttpContext.Session.GetString(CartKey);
            return json == null ? new() : JsonSerializer.Deserialize<List<OrderItemViewModel>>(json)!;
        }

        private void SaveCart(List<OrderItemViewModel> cart)
            => HttpContext.Session.SetString(CartKey, JsonSerializer.Serialize(cart));

        private int? GetCurrentUserId()
        {
            var str = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(str, out int id) ? id : null;
        }

        // ── GET /Store ────────────────────────────────────────────────
        public async Task<IActionResult> Index(string search = "", string category = "Tất cả",
            int? brandId = null, decimal minPrice = 0, decimal maxPrice = 0)
        {
            // Giá max tuyệt đối
            var absMax = await _db.Products.MaxAsync(p => (decimal?)p.Price) ?? 100_000_000m;
            absMax = Math.Ceiling(absMax / 1_000_000m) * 1_000_000m;
            if (maxPrice <= 0) maxPrice = absMax;

            // Query sản phẩm
            var query = _db.Products
                .Include(p => p.Brand)
                .Include(p => p.CategoryNav)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(p => p.Name.Contains(search) || p.Description.Contains(search));

            if (category != "Tất cả")
                query = query.Where(p => p.Category == category);

            if (brandId.HasValue)
                query = query.Where(p => p.BrandId == brandId.Value);

            query = query.Where(p => p.Price >= minPrice && p.Price <= maxPrice);

            var products = await query.OrderByDescending(p => p.IsFeatured).ThenByDescending(p => p.Sold).ToListAsync();

            // Wishlist của user hiện tại
            var userId = GetCurrentUserId();
            var wishlistIds = userId.HasValue
                ? (await _db.Wishlists.Where(w => w.UserId == userId.Value).Select(w => w.ProductId).ToListAsync()).ToHashSet()
                : new HashSet<int>();

            // Review count per product
            var productIds = products.Select(p => p.Id).ToList();
            var reviewCounts = await _db.ProductReviews
                .Where(r => productIds.Contains(r.ProductId) && r.IsApproved)
                .GroupBy(r => r.ProductId)
                .Select(g => new { ProductId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.ProductId, x => x.Count);

            // Categories từ DB (có sản phẩm)
            var categories = await _db.Categories
                .Where(c => c.IsActive && c.ParentId == null)
                .OrderBy(c => c.DisplayOrder)
                .Select(c => new CategoryNavItem
                {
                    Id = c.Id, Name = c.Name, Slug = c.Slug, Icon = c.Icon,
                    ProductCount = _db.Products.Count(p => p.Category == c.Name)
                }).ToListAsync();

            // Brands từ DB (có sản phẩm)
            var brands = await _db.Brands
                .Where(b => b.IsActive && b.Products.Any())
                .OrderBy(b => b.Name)
                .Select(b => new BrandFilterItem
                {
                    Id = b.Id, Name = b.Name, LogoUrl = b.LogoUrl,
                    ProductCount = b.Products.Count
                }).ToListAsync();

            // Promotions đang active
            var now = DateTime.Now;
            var promotions = await _db.Promotions
                .Where(p => p.IsActive && p.StartDate <= now && p.EndDate >= now)
                .OrderByDescending(p => p.DiscountValue)
                .Take(3)
                .Select(p => new PromotionBannerItem
                {
                    Code = p.Code,
                    Description = p.Description,
                    DiscountType = p.DiscountType,
                    DiscountValue = p.DiscountValue
                }).ToListAsync();

            var vm = new StoreIndexViewModel
            {
                Products = products.Select(p => MapToVm(p, wishlistIds, reviewCounts)).ToList(),
                SearchTerm = search,
                SelectedCategory = category,
                SelectedBrandId = brandId,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                AbsMax = absMax,
                Categories = new List<CategoryNavItem>
                    { new() { Name = "Tất cả", Slug = "tat-ca", Icon = "🏪" } }
                    .Concat(categories).ToList(),
                Brands = brands,
                Promotions = promotions,
                TotalCount = products.Count
            };

            ViewBag.CartCount = GetCart().Sum(i => i.Quantity);
            return View(vm);
        }

        // ── GET /Store/Detail/5 ───────────────────────────────────────
        public async Task<IActionResult> Detail(int id)
        {
            var p = await _db.Products
                .Include(x => x.Brand)
                .Include(x => x.CategoryNav)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (p == null) return NotFound();

            var userId = GetCurrentUserId();
            var wishlistIds = userId.HasValue
                ? (await _db.Wishlists.Where(w => w.UserId == userId.Value).Select(w => w.ProductId).ToListAsync()).ToHashSet()
                : new HashSet<int>();

            // Reviews đã duyệt
            var reviews = await _db.ProductReviews
                .Where(r => r.ProductId == id && r.IsApproved)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new ProductReviewItem
                {
                    ReviewerName = r.ReviewerName,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt
                }).ToListAsync();

            // Sản phẩm cùng danh mục
            var related = await _db.Products
                .Include(x => x.Brand)
                .Where(x => x.Category == p.Category && x.Id != id)
                .OrderByDescending(x => x.Sold)
                .Take(4)
                .ToListAsync();

            var reviewCounts = new Dictionary<int, int>();

            var vm = new StoreDetailViewModel
            {
                Product = MapToVm(p, wishlistIds, reviewCounts),
                Reviews = reviews,
                RelatedProducts = related.Select(r => MapToVm(r, wishlistIds, reviewCounts)).ToList()
            };

            ViewBag.CartCount = GetCart().Sum(i => i.Quantity);
            return View(vm);
        }

        // ── POST /Store/AddToCart ─────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int productId, int qty = 1)
        {
            var product = await _db.Products.FindAsync(productId);
            if (product == null) return NotFound();

            var cart = GetCart();
            var existing = cart.FirstOrDefault(i => i.ProductId == productId);
            if (existing != null)
                existing.Quantity += qty;
            else
                cart.Add(new OrderItemViewModel
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    ProductImage = product.ImageUrl,
                    UnitPrice = product.Price,
                    Quantity = qty
                });

            SaveCart(cart);
            TempData["Success"] = $"Đã thêm \"{product.Name}\" vào giỏ hàng!";
            return RedirectToAction(nameof(Index));
        }

        // ── POST /Store/ToggleWishlist ─────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleWishlist(int productId, string returnUrl = "")
        {
            var userId = GetCurrentUserId();
            if (!userId.HasValue) return RedirectToAction("Login", "Account");

            var existing = await _db.Wishlists
                .FirstOrDefaultAsync(w => w.UserId == userId.Value && w.ProductId == productId);

            if (existing != null)
            {
                _db.Wishlists.Remove(existing);
                TempData["Success"] = "Đã bỏ khỏi danh sách yêu thích.";
            }
            else
            {
                _db.Wishlists.Add(new Wishlist
                {
                    UserId = userId.Value,
                    ProductId = productId,
                    AddedAt = DateTime.Now
                });
                TempData["Success"] = "Đã thêm vào danh sách yêu thích! ❤️";
            }

            await _db.SaveChangesAsync();
            return returnUrl.Length > 0 ? Redirect(returnUrl) : RedirectToAction(nameof(Index));
        }

        // ── GET /Store/Cart ───────────────────────────────────────────
        public IActionResult Cart()
        {
            var cart = GetCart();
            ViewBag.Total = cart.Sum(i => i.Subtotal);
            return View(cart);
        }

        // ── POST /Store/UpdateCart ────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult UpdateCart(int productId, int qty)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                if (qty <= 0) cart.Remove(item);
                else item.Quantity = qty;
            }
            SaveCart(cart);
            return RedirectToAction(nameof(Cart));
        }

        // ── POST /Store/RemoveFromCart ────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult RemoveFromCart(int productId)
        {
            var cart = GetCart();
            cart.RemoveAll(i => i.ProductId == productId);
            SaveCart(cart);
            return RedirectToAction(nameof(Cart));
        }

        // ── GET /Store/Checkout ───────────────────────────────────────
        public IActionResult Checkout()
        {
            var cart = GetCart();
            if (!cart.Any()) return RedirectToAction(nameof(Cart));

            var userName = User.FindFirst(ClaimTypes.Name)?.Value ?? "";
            var vm = new CheckoutViewModel
            {
                CustomerName = userName,
                CartItems = cart,
                Total = cart.Sum(i => i.Subtotal)
            };
            return View(vm);
        }

        // ── POST /Store/Checkout ──────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var cart = GetCart();
            if (!cart.Any()) return RedirectToAction(nameof(Cart));

            var userId = GetCurrentUserId();

            var lastId = await _db.Orders.OrderByDescending(o => o.OrderDate).Select(o => o.Id).FirstOrDefaultAsync();
            int nextNum = 1;
            if (lastId != null && lastId.StartsWith("DH-") && int.TryParse(lastId[3..], out int n)) nextNum = n + 1;
            var orderId = $"DH-{nextNum:D3}";

            var order = new Order
            {
                Id = orderId,
                CustomerName = vm.CustomerName,
                Phone = vm.Phone,
                Address = vm.Address,
                Total = cart.Sum(i => i.Subtotal),
                Status = "pending",
                OrderDate = DateTime.Now,
                UserId = userId
            };

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();

            foreach (var item in cart)
            {
                _db.OrderItems.Add(new OrderItem
                {
                    OrderId = orderId,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                });

                var product = await _db.Products.FindAsync(item.ProductId);
                if (product != null)
                {
                    product.Stock = Math.Max(0, product.Stock - item.Quantity);
                    product.Sold += item.Quantity;
                }
            }

            await _db.SaveChangesAsync();
            SaveCart(new List<OrderItemViewModel>());

            TempData["OrderId"] = orderId;
            TempData["OrderTotal"] = cart.Sum(i => i.Subtotal).ToString();
            return RedirectToAction(nameof(Success));
        }

        // ── GET /Store/Success ────────────────────────────────────────
        public IActionResult Success()
        {
            ViewBag.OrderId = TempData["OrderId"];
            ViewBag.OrderTotal = TempData["OrderTotal"];
            return View();
        }

        // ── GET /Store/MyOrders ───────────────────────────────────────
        public async Task<IActionResult> MyOrders()
        {
            var userId = GetCurrentUserId();
            if (!userId.HasValue) return Unauthorized();

            var orders = await _db.Orders
                .Include(o => o.Items).ThenInclude(i => i.Product)
                .Where(o => o.UserId == userId.Value)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            ViewBag.CartCount = GetCart().Sum(i => i.Quantity);
            return View(orders.Select(o => new OrderViewModel
            {
                Id = o.Id,
                CustomerName = o.CustomerName,
                Phone = o.Phone,
                Address = o.Address,
                Total = o.Total,
                Status = o.Status,
                OrderDate = o.OrderDate,
                Items = o.Items.Select(i => new OrderItemViewModel
                {
                    ProductId = i.ProductId,
                    ProductName = i.Product?.Name ?? "",
                    ProductImage = i.Product?.ImageUrl ?? "",
                    UnitPrice = i.UnitPrice,
                    Quantity = i.Quantity
                }).ToList()
            }));
        }

        // ── Helper: Map Product → ProductViewModel ────────────────────
        private static ProductViewModel MapToVm(Product p, HashSet<int> wishlistIds, Dictionary<int, int> reviewCounts) => new()
        {
            Id = p.Id,
            Name = p.Name,
            Category = p.Category,
            Price = p.Price,
            OriginalPrice = p.OriginalPrice,
            Stock = p.Stock,
            Sku = p.Sku,
            Description = p.Description,
            ImageUrl = p.ImageUrl,
            IsFeatured = p.IsFeatured,
            Rating = p.Rating,
            Sold = p.Sold,
            BrandName = p.Brand?.Name,
            BrandLogo = p.Brand?.LogoUrl,
            CategorySlug = p.CategoryNav?.Slug,
            CategoryIcon = p.CategoryNav?.Icon,
            ReviewCount = reviewCounts.TryGetValue(p.Id, out var cnt) ? cnt : 0,
            IsWishlisted = wishlistIds.Contains(p.Id)
        };
    }
}
