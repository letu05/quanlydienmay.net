using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyDienMay_MVC.Data;
using QuanLyDienMay_MVC.Models.Entities;
using QuanLyDienMay_MVC.Models.ViewModels;

namespace QuanLyDienMay_MVC.Controllers
{
    [Authorize(Roles = "admin,staff")]
    public class ProductsController : Controller
    {
        private readonly AppDbContext _db;
        private static readonly List<string> Categories = new()
        {
            "Điện thoại", "Laptop", "TV", "Tủ lạnh", "Máy tính bảng", "Âm thanh"
        };

        public ProductsController(AppDbContext db) { _db = db; }

        // GET /Products
        public async Task<IActionResult> Index(string search = "", string category = "Tất cả")
        {
            var query = _db.Products.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(p => p.Name.Contains(search) || p.Sku.Contains(search));

            if (category != "Tất cả")
                query = query.Where(p => p.Category == category);

            var products = await query.OrderBy(p => p.Name).ToListAsync();
            var all = await _db.Products.ToListAsync();

            var vm = new ProductListViewModel
            {
                Products = products.Select(MapToVm),
                SearchTerm = search,
                Category = category,
                Categories = new List<string> { "Tất cả" }.Concat(Categories).ToList(),
                TotalCount = all.Count,
                LowStockCount = all.Count(p => p.Stock < 5)
            };

            return View(vm);
        }

        // GET /Products/Create
        public IActionResult Create()
        {
            ViewBag.Categories = Categories;
            return View(new ProductViewModel());
        }

        // POST /Products/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = Categories;
                return View(vm);
            }

            if (_db.Products.Any(p => p.Sku == vm.Sku))
            {
                ModelState.AddModelError("Sku", "Mã SKU đã tồn tại");
                ViewBag.Categories = Categories;
                return View(vm);
            }

            var product = new Product
            {
                Name = vm.Name,
                Category = vm.Category,
                Price = vm.Price,
                OriginalPrice = vm.OriginalPrice,
                Stock = vm.Stock,
                Sku = vm.Sku,
                Description = vm.Description,
                ImageUrl = vm.ImageUrl,
                IsFeatured = vm.IsFeatured,
                Rating = 5.0,
                Sold = 0
            };

            _db.Products.Add(product);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Thêm sản phẩm thành công!";
            return RedirectToAction(nameof(Index));
        }

        // GET /Products/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var p = await _db.Products.FindAsync(id);
            if (p == null) return NotFound();
            ViewBag.Categories = Categories;
            return View(MapToVm(p));
        }

        // POST /Products/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = Categories;
                return View(vm);
            }

            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound();

            if (_db.Products.Any(p => p.Sku == vm.Sku && p.Id != id))
            {
                ModelState.AddModelError("Sku", "Mã SKU đã tồn tại");
                ViewBag.Categories = Categories;
                return View(vm);
            }

            product.Name = vm.Name;
            product.Category = vm.Category;
            product.Price = vm.Price;
            product.OriginalPrice = vm.OriginalPrice;
            product.Stock = vm.Stock;
            product.Sku = vm.Sku;
            product.Description = vm.Description;
            product.ImageUrl = vm.ImageUrl;
            product.IsFeatured = vm.IsFeatured;

            await _db.SaveChangesAsync();
            TempData["Success"] = "Cập nhật sản phẩm thành công!";
            return RedirectToAction(nameof(Index));
        }

        // POST /Products/Delete/5
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound();
            _db.Products.Remove(product);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Đã xóa sản phẩm.";
            return RedirectToAction(nameof(Index));
        }

        // GET /Products/Detail/5
        public async Task<IActionResult> Detail(int id)
        {
            var p = await _db.Products.FindAsync(id);
            if (p == null) return NotFound();
            return View(MapToVm(p));
        }

        private static ProductViewModel MapToVm(Product p) => new()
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
            Sold = p.Sold
        };
    }
}
