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

        public ProductsController(AppDbContext db) { _db = db; }

        // Lấy danh sách category entity từ DB
        private async Task<List<Category>> GetCategoryEntitiesAsync()
        {
            var fromDb = await _db.Categories
                .Where(c => c.IsActive)
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.Name)
                .ToListAsync();
            return fromDb;
        }

        // Lấy danh sách string (giữ tương thích cũ)
        private async Task<List<string>> GetCategoriesAsync()
        {
            var entities = await GetCategoryEntitiesAsync();
            if (entities.Any()) return entities.Select(c => c.Name).ToList();
            // Fallback: nếu DB chưa có category entity
            return await _db.Products.Select(p => p.Category).Distinct().OrderBy(c => c).ToListAsync();
        }

        // Lấy danh sách brand entity từ DB
        private async Task<List<Brand>> GetBrandEntitiesAsync()
        {
            return await _db.Brands
                .Where(b => b.IsActive)
                .OrderBy(b => b.Name)
                .ToListAsync();
        }

        // Load ViewBag cho Create/Edit form
        private async Task LoadFormDataAsync()
        {
            ViewBag.Categories = await GetCategoryEntitiesAsync();
            ViewBag.Brands = await GetBrandEntitiesAsync();
        }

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
                Categories = new List<string> { "Tất cả" }.Concat(await GetCategoriesAsync()).ToList(),
                TotalCount = all.Count,
                LowStockCount = all.Count(p => p.Stock < 5)
            };

            return View(vm);
        }

        // GET /Products/Create
        public async Task<IActionResult> Create()
        {
            await LoadFormDataAsync();
            return View(new ProductViewModel());
        }

        // POST /Products/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                await LoadFormDataAsync();
                return View(vm);
            }

            if (_db.Products.Any(p => p.Sku == vm.Sku))
            {
                ModelState.AddModelError("Sku", "Mã SKU đã tồn tại");
                await LoadFormDataAsync();
                return View(vm);
            }

            // Resolve CategoryId từ tên
            int? categoryId = null;
            if (!string.IsNullOrEmpty(vm.Category))
            {
                var cat = await _db.Categories.FirstOrDefaultAsync(c => c.Name == vm.Category);
                categoryId = cat?.Id;
            }

            var product = new Product
            {
                Name = vm.Name,
                Category = vm.Category,
                CategoryId = categoryId,
                BrandId = vm.BrandId,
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
            await LoadFormDataAsync();
            return View(MapToVm(p));
        }

        // POST /Products/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                await LoadFormDataAsync();
                return View(vm);
            }

            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound();

            if (_db.Products.Any(p => p.Sku == vm.Sku && p.Id != id))
            {
                ModelState.AddModelError("Sku", "Mã SKU đã tồn tại");
                await LoadFormDataAsync();
                return View(vm);
            }

            // Resolve CategoryId từ tên
            int? categoryId = null;
            if (!string.IsNullOrEmpty(vm.Category))
            {
                var cat = await _db.Categories.FirstOrDefaultAsync(c => c.Name == vm.Category);
                categoryId = cat?.Id;
            }

            product.Name = vm.Name;
            product.Category = vm.Category;
            product.CategoryId = categoryId;
            product.BrandId = vm.BrandId;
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
            CategoryId = p.CategoryId,
            BrandId = p.BrandId,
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
