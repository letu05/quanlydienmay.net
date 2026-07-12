using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyDienMay_MVC.Data;
using QuanLyDienMay_MVC.Models.Entities;

namespace QuanLyDienMay_MVC.Controllers
{
    [Authorize(Roles = "admin,staff")]
    public class BrandsController : Controller
    {
        private readonly AppDbContext _db;
        public BrandsController(AppDbContext db) { _db = db; }

        // GET /Brands/ForCategory?categoryId=5  ← AJAX endpoint
        [AllowAnonymous]
        public async Task<IActionResult> ForCategory(int categoryId)
        {
            // Lấy brands có liên kết với category này
            var brands = await _db.Brands
                .Where(b => b.IsActive && b.Categories.Any(c => c.Id == categoryId))
                .OrderBy(b => b.Name)
                .Select(b => new { b.Id, b.Name, b.LogoUrl, b.Country })
                .ToListAsync();

            // Nếu category chưa có brand nào → trả về tất cả brands
            if (!brands.Any())
            {
                brands = await _db.Brands
                    .Where(b => b.IsActive)
                    .OrderBy(b => b.Name)
                    .Select(b => new { b.Id, b.Name, b.LogoUrl, b.Country })
                    .ToListAsync();
            }

            return Json(brands);
        }

        // GET /Brands
        public async Task<IActionResult> Index()
        {
            var brands = await _db.Brands
                .OrderBy(b => b.Name)
                .ToListAsync();

            // Đếm số sản phẩm mỗi hãng
            var counts = await _db.Products
                .Where(p => p.BrandId != null)
                .GroupBy(p => p.BrandId)
                .Select(g => new { BrandId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.BrandId!.Value, x => x.Count);

            ViewBag.ProductCounts = counts;
            return View(brands);
        }

        // GET /Brands/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.AllCategories = await _db.Categories
                .Where(c => c.IsActive && c.ParentId == null)
                .OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name)
                .ToListAsync();
            return View(new Brand());
        }

        // POST /Brands/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Brand model, [FromForm] List<int> SelectedCategoryIds)
        {
            if (string.IsNullOrWhiteSpace(model.Slug))
                model.Slug = GenerateSlug(model.Name);

            if (await _db.Brands.AnyAsync(b => b.Slug == model.Slug))
                ModelState.AddModelError("Slug", "Slug đã tồn tại, hãy nhập slug khác");

            if (!ModelState.IsValid)
            {
                ViewBag.AllCategories = await _db.Categories
                    .Where(c => c.IsActive && c.ParentId == null)
                    .OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name).ToListAsync();
                return View(model);
            }

            // Thêm brand trước
            _db.Brands.Add(model);
            await _db.SaveChangesAsync();

            // Liên kết với các danh mục đã chọn
            if (SelectedCategoryIds.Any())
            {
                var cats = await _db.Categories
                    .Where(c => SelectedCategoryIds.Contains(c.Id)).ToListAsync();
                model.Categories = cats;
                await _db.SaveChangesAsync();
            }

            TempData["Success"] = $"Đã thêm thương hiệu \"{model.Name}\"!";
            return RedirectToAction(nameof(Index));
        }

        // GET /Brands/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var brand = await _db.Brands
                .Include(b => b.Categories)
                .FirstOrDefaultAsync(b => b.Id == id);
            if (brand == null) return NotFound();

            ViewBag.AllCategories = await _db.Categories
                .Where(c => c.IsActive && c.ParentId == null)
                .OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name).ToListAsync();
            ViewBag.SelectedCategoryIds = brand.Categories.Select(c => c.Id).ToList();
            return View(brand);
        }

        // POST /Brands/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Brand model, [FromForm] List<int> SelectedCategoryIds)
        {
            var brand = await _db.Brands
                .Include(b => b.Categories)
                .FirstOrDefaultAsync(b => b.Id == id);
            if (brand == null) return NotFound();

            if (string.IsNullOrWhiteSpace(model.Slug))
                model.Slug = GenerateSlug(model.Name);

            if (await _db.Brands.AnyAsync(b => b.Slug == model.Slug && b.Id != id))
                ModelState.AddModelError("Slug", "Slug đã tồn tại");

            if (!ModelState.IsValid)
            {
                ViewBag.AllCategories = await _db.Categories
                    .Where(c => c.IsActive && c.ParentId == null)
                    .OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name).ToListAsync();
                ViewBag.SelectedCategoryIds = brand.Categories.Select(c => c.Id).ToList();
                return View(model);
            }

            brand.Name = model.Name;
            brand.Slug = model.Slug;
            brand.LogoUrl = model.LogoUrl;
            brand.Country = model.Country;
            brand.IsActive = model.IsActive;

            // Cập nhật liên kết danh mục
            var newCats = await _db.Categories
                .Where(c => SelectedCategoryIds.Contains(c.Id)).ToListAsync();
            brand.Categories.Clear();
            foreach (var cat in newCats) brand.Categories.Add(cat);

            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã cập nhật thương hiệu \"{brand.Name}\"!";
            return RedirectToAction(nameof(Index));
        }

        // POST /Brands/ToggleActive/5
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var brand = await _db.Brands.FindAsync(id);
            if (brand == null) return NotFound();

            brand.IsActive = !brand.IsActive;
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Thương hiệu \"{brand.Name}\" {(brand.IsActive ? "đã bật" : "đã tắt")}.";
            return RedirectToAction(nameof(Index));
        }

        // POST /Brands/Delete/5
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var brand = await _db.Brands.Include(b => b.Products).FirstOrDefaultAsync(b => b.Id == id);
            if (brand == null) return NotFound();

            if (brand.Products.Any())
            {
                TempData["Error"] = $"Không thể xóa – có {brand.Products.Count} sản phẩm thuộc thương hiệu này.";
                return RedirectToAction(nameof(Index));
            }

            _db.Brands.Remove(brand);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã xóa thương hiệu \"{brand.Name}\".";
            return RedirectToAction(nameof(Index));
        }

        // ── Slug helper ──────────────────────────────────────────────
        private static string GenerateSlug(string name)
        {
            var slug = name.ToLower().Trim();
            var map = new Dictionary<string, string>
            {
                {"đ","d"},{"á","a"},{"à","a"},{"ả","a"},{"ã","a"},{"ạ","a"},
                {"ă","a"},{"ắ","a"},{"ằ","a"},{"ặ","a"},{"â","a"},{"ấ","a"},{"ầ","a"},{"ậ","a"},
                {"é","e"},{"è","e"},{"ẹ","e"},{"ê","e"},{"ế","e"},{"ề","e"},{"ệ","e"},
                {"í","i"},{"ì","i"},{"ị","i"},{"ó","o"},{"ò","o"},{"ọ","o"},
                {"ô","o"},{"ố","o"},{"ồ","o"},{"ộ","o"},{"ơ","o"},{"ớ","o"},{"ờ","o"},{"ợ","o"},
                {"ú","u"},{"ù","u"},{"ụ","u"},{"ư","u"},{"ứ","u"},{"ừ","u"},{"ự","u"},
                {"ý","y"},{"ỳ","y"},{"ỵ","y"}
            };
            foreach (var kv in map) slug = slug.Replace(kv.Key, kv.Value);
            slug = System.Text.RegularExpressions.Regex.Replace(slug, @"[^a-z0-9\s-]", "");
            slug = System.Text.RegularExpressions.Regex.Replace(slug, @"\s+", "-");
            return slug.Trim('-');
        }
    }
}
