using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyDienMay_MVC.Data;
using QuanLyDienMay_MVC.Models.Entities;

namespace QuanLyDienMay_MVC.Controllers
{
    [Authorize(Roles = "admin,staff")]
    public class CategoriesController : Controller
    {
        private readonly AppDbContext _db;

        public CategoriesController(AppDbContext db) { _db = db; }

        // GET /Categories
        public async Task<IActionResult> Index()
        {
            var categories = await _db.Categories
                .Include(c => c.Parent)
                .Include(c => c.Children)
                .OrderBy(c => c.ParentId == null ? 0 : 1)
                .ThenBy(c => c.DisplayOrder)
                .ThenBy(c => c.Name)
                .ToListAsync();

            // Thống kê số sản phẩm cho mỗi danh mục
            var productCounts = await _db.Products
                .GroupBy(p => p.Category)
                .Select(g => new { Name = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Name, x => x.Count);

            ViewBag.ProductCounts = productCounts;
            return View(categories);
        }

        // GET /Categories/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.ParentCategories = await _db.Categories
                .Where(c => c.ParentId == null && c.IsActive)
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync();
            return View(new Category());
        }

        // POST /Categories/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category model)
        {
            // Tự tạo slug nếu để trống
            if (string.IsNullOrWhiteSpace(model.Slug))
                model.Slug = GenerateSlug(model.Name);

            // Kiểm tra slug trùng
            if (await _db.Categories.AnyAsync(c => c.Slug == model.Slug))
                ModelState.AddModelError("Slug", "Slug đã tồn tại, hãy nhập slug khác");

            if (!ModelState.IsValid)
            {
                ViewBag.ParentCategories = await _db.Categories
                    .Where(c => c.ParentId == null && c.IsActive).OrderBy(c => c.DisplayOrder).ToListAsync();
                return View(model);
            }

            _db.Categories.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã thêm danh mục \"{model.Name}\"!";
            return RedirectToAction(nameof(Index));
        }

        // GET /Categories/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var cat = await _db.Categories.FindAsync(id);
            if (cat == null) return NotFound();

            ViewBag.ParentCategories = await _db.Categories
                .Where(c => c.ParentId == null && c.Id != id && c.IsActive)
                .OrderBy(c => c.DisplayOrder).ToListAsync();
            return View(cat);
        }

        // POST /Categories/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Category model)
        {
            var cat = await _db.Categories.FindAsync(id);
            if (cat == null) return NotFound();

            if (string.IsNullOrWhiteSpace(model.Slug))
                model.Slug = GenerateSlug(model.Name);

            if (await _db.Categories.AnyAsync(c => c.Slug == model.Slug && c.Id != id))
                ModelState.AddModelError("Slug", "Slug đã tồn tại");

            // Ngăn tự làm cha của chính nó
            if (model.ParentId == id)
                ModelState.AddModelError("ParentId", "Danh mục không thể là cha của chính nó");

            if (!ModelState.IsValid)
            {
                ViewBag.ParentCategories = await _db.Categories
                    .Where(c => c.ParentId == null && c.Id != id && c.IsActive)
                    .OrderBy(c => c.DisplayOrder).ToListAsync();
                return View(model);
            }

            cat.Name = model.Name;
            cat.Slug = model.Slug;
            cat.Icon = model.Icon;
            cat.ImageUrl = model.ImageUrl;
            cat.ParentId = model.ParentId;
            cat.DisplayOrder = model.DisplayOrder;
            cat.IsActive = model.IsActive;

            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã cập nhật danh mục \"{cat.Name}\"!";
            return RedirectToAction(nameof(Index));
        }

        // POST /Categories/ToggleActive/5
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var cat = await _db.Categories.FindAsync(id);
            if (cat == null) return NotFound();

            cat.IsActive = !cat.IsActive;
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Danh mục \"{cat.Name}\" {(cat.IsActive ? "đã bật" : "đã tắt")}.";
            return RedirectToAction(nameof(Index));
        }

        // POST /Categories/Delete/5
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var cat = await _db.Categories.Include(c => c.Children).FirstOrDefaultAsync(c => c.Id == id);
            if (cat == null) return NotFound();

            if (cat.Children.Any())
            {
                TempData["Error"] = "Không thể xóa danh mục đang có danh mục con. Hãy xóa hoặc chuyển danh mục con trước.";
                return RedirectToAction(nameof(Index));
            }

            var productCount = await _db.Products.CountAsync(p => p.Category == cat.Name);
            if (productCount > 0)
            {
                TempData["Error"] = $"Không thể xóa – có {productCount} sản phẩm thuộc danh mục này.";
                return RedirectToAction(nameof(Index));
            }

            _db.Categories.Remove(cat);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã xóa danh mục \"{cat.Name}\".";
            return RedirectToAction(nameof(Index));
        }

        // ── Helper: tạo slug từ tên ───────────────────────────────────
        private static string GenerateSlug(string name)
        {
            var slug = name.ToLower().Trim();
            var map = new Dictionary<string, string>
            {
                {"đ","d"},{"á","a"},{"à","a"},{"ả","a"},{"ã","a"},{"ạ","a"},
                {"ă","a"},{"ắ","a"},{"ằ","a"},{"ẳ","a"},{"ẵ","a"},{"ặ","a"},
                {"â","a"},{"ấ","a"},{"ầ","a"},{"ẩ","a"},{"ẫ","a"},{"ậ","a"},
                {"é","e"},{"è","e"},{"ẻ","e"},{"ẽ","e"},{"ẹ","e"},
                {"ê","e"},{"ế","e"},{"ề","e"},{"ể","e"},{"ễ","e"},{"ệ","e"},
                {"í","i"},{"ì","i"},{"ỉ","i"},{"ĩ","i"},{"ị","i"},
                {"ó","o"},{"ò","o"},{"ỏ","o"},{"õ","o"},{"ọ","o"},
                {"ô","o"},{"ố","o"},{"ồ","o"},{"ổ","o"},{"ỗ","o"},{"ộ","o"},
                {"ơ","o"},{"ớ","o"},{"ờ","o"},{"ở","o"},{"ỡ","o"},{"ợ","o"},
                {"ú","u"},{"ù","u"},{"ủ","u"},{"ũ","u"},{"ụ","u"},
                {"ư","u"},{"ứ","u"},{"ừ","u"},{"ử","u"},{"ữ","u"},{"ự","u"},
                {"ý","y"},{"ỳ","y"},{"ỷ","y"},{"ỹ","y"},{"ỵ","y"}
            };
            foreach (var kv in map) slug = slug.Replace(kv.Key, kv.Value);
            slug = System.Text.RegularExpressions.Regex.Replace(slug, @"[^a-z0-9\s-]", "");
            slug = System.Text.RegularExpressions.Regex.Replace(slug, @"\s+", "-");
            return slug.Trim('-');
        }
    }
}
