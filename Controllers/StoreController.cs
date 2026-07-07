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

        // ── Cart helpers ──────────────────────────────────────────

        private List<OrderItemViewModel> GetCart()
        {
            var json = HttpContext.Session.GetString(CartKey);
            return json == null ? new() : JsonSerializer.Deserialize<List<OrderItemViewModel>>(json)!;
        }

        private void SaveCart(List<OrderItemViewModel> cart)
            => HttpContext.Session.SetString(CartKey, JsonSerializer.Serialize(cart));

        // GET /Store
        public async Task<IActionResult> Index(string search = "", string category = "Tất cả")
        {
            var query = _db.Products.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(p => p.Name.Contains(search) || p.Description.Contains(search));

            if (category != "Tất cả")
                query = query.Where(p => p.Category == category);

            var products = await query.OrderByDescending(p => p.IsFeatured).ThenByDescending(p => p.Sold).ToListAsync();
            var categories = new List<string> { "Tất cả" }.Concat(await _db.Products.Select(p => p.Category).Distinct().OrderBy(c => c).ToListAsync()).ToList();

            ViewBag.SearchTerm = search;
            ViewBag.Category = category;
            ViewBag.Categories = categories;
            ViewBag.CartCount = GetCart().Sum(i => i.Quantity);

            return View(products.Select(p => new ProductViewModel
            {
                Id = p.Id, Name = p.Name, Category = p.Category, Price = p.Price,
                OriginalPrice = p.OriginalPrice, Stock = p.Stock, Sku = p.Sku,
                Description = p.Description, ImageUrl = p.ImageUrl, IsFeatured = p.IsFeatured,
                Rating = p.Rating, Sold = p.Sold
            }));
        }

        // GET /Store/Detail/5
        public async Task<IActionResult> Detail(int id)
        {
            var p = await _db.Products.FindAsync(id);
            if (p == null) return NotFound();
            ViewBag.CartCount = GetCart().Sum(i => i.Quantity);
            return View(new ProductViewModel
            {
                Id = p.Id, Name = p.Name, Category = p.Category, Price = p.Price,
                OriginalPrice = p.OriginalPrice, Stock = p.Stock, Sku = p.Sku,
                Description = p.Description, ImageUrl = p.ImageUrl, IsFeatured = p.IsFeatured,
                Rating = p.Rating, Sold = p.Sold
            });
        }

        // POST /Store/AddToCart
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

        // GET /Store/Cart
        public IActionResult Cart()
        {
            var cart = GetCart();
            ViewBag.Total = cart.Sum(i => i.Subtotal);
            return View(cart);
        }

        // POST /Store/UpdateCart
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

        // POST /Store/RemoveFromCart
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult RemoveFromCart(int productId)
        {
            var cart = GetCart();
            cart.RemoveAll(i => i.ProductId == productId);
            SaveCart(cart);
            return RedirectToAction(nameof(Cart));
        }

        // GET /Store/Checkout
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

        // POST /Store/Checkout
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var cart = GetCart();
            if (!cart.Any()) return RedirectToAction(nameof(Cart));

            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int.TryParse(userIdStr, out int userId);

            // Tạo mã đơn hàng tự động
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
                UserId = userId > 0 ? userId : null
            };

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();

            // Thêm order items
            foreach (var item in cart)
            {
                _db.OrderItems.Add(new OrderItem
                {
                    OrderId = orderId,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                });

                // Giảm tồn kho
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

        // GET /Store/Success
        public IActionResult Success()
        {
            ViewBag.OrderId = TempData["OrderId"];
            ViewBag.OrderTotal = TempData["OrderTotal"];
            return View();
        }

        // GET /Store/MyOrders
        public async Task<IActionResult> MyOrders()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized();

            var orders = await _db.Orders
                .Include(o => o.Items).ThenInclude(i => i.Product)
                .Where(o => o.UserId == userId)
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
    }
}
