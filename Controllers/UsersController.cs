using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyDienMay_MVC.Data;
using QuanLyDienMay_MVC.Models.Entities;
using QuanLyDienMay_MVC.Models.ViewModels;

namespace QuanLyDienMay_MVC.Controllers
{
    [Authorize(Roles = "admin")]
    public class UsersController : Controller
    {
        private readonly AppDbContext _db;
        public UsersController(AppDbContext db) { _db = db; }

        // GET /Users
        public async Task<IActionResult> Index(string role = "all", string search = "")
        {
            var query = _db.Users.AsQueryable();

            if (role != "all")
                query = query.Where(u => u.Role == role);

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(u => u.Name.Contains(search) || u.Email.Contains(search));

            var users = await query.OrderBy(u => u.Name).ToListAsync();
            var all = await _db.Users.ToListAsync();

            var vm = new UserListViewModel
            {
                Users = users.Select(MapToVm),
                RoleFilter = role,
                SearchTerm = search,
                AdminCount = all.Count(u => u.Role == "admin"),
                StaffCount = all.Count(u => u.Role == "staff"),
                CustomerCount = all.Count(u => u.Role == "customer"),
                ActiveCount = all.Count(u => u.IsActive)
            };

            return View(vm);
        }

        // GET /Users/Create
        public IActionResult Create() => View(new UserViewModel());

        // POST /Users/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserViewModel vm)
        {
            if (string.IsNullOrWhiteSpace(vm.Password))
                ModelState.AddModelError("Password", "Mật khẩu là bắt buộc khi tạo mới");

            if (!ModelState.IsValid) return View(vm);

            if (_db.Users.Any(u => u.Email == vm.Email))
            {
                ModelState.AddModelError("Email", "Email đã tồn tại");
                return View(vm);
            }

            var user = new User
            {
                Name = vm.Name,
                Email = vm.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(vm.Password!),
                Phone = vm.Phone,
                Role = vm.Role,
                IsActive = vm.IsActive,
                CreatedAt = DateTime.Now,
                Avatar = vm.Name.Length > 0 ? vm.Name[0].ToString().ToUpper() : "U"
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Thêm người dùng thành công!";
            return RedirectToAction(nameof(Index));
        }

        // GET /Users/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var u = await _db.Users.FindAsync(id);
            if (u == null) return NotFound();
            return View(MapToVm(u));
        }

        // POST /Users/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UserViewModel vm)
        {
            // Password không bắt buộc khi edit
            ModelState.Remove("Password");
            if (!ModelState.IsValid) return View(vm);

            var user = await _db.Users.FindAsync(id);
            if (user == null) return NotFound();

            var currentUserId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
            if (user.Id == currentUserId)
            {
                vm.Role = user.Role;
                vm.IsActive = user.IsActive;
            }

            if (_db.Users.Any(u => u.Email == vm.Email && u.Id != id))
            {
                ModelState.AddModelError("Email", "Email đã tồn tại");
                return View(vm);
            }

            user.Name = vm.Name;
            user.Email = vm.Email;
            user.Phone = vm.Phone;
            user.Role = vm.Role;
            user.IsActive = vm.IsActive;
            user.Avatar = vm.Name.Length > 0 ? vm.Name[0].ToString().ToUpper() : user.Avatar;

            if (!string.IsNullOrWhiteSpace(vm.Password))
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(vm.Password);

            await _db.SaveChangesAsync();
            TempData["Success"] = "Cập nhật người dùng thành công!";
            return RedirectToAction(nameof(Index));
        }

        // POST /Users/Delete/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var currentUserId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
            if (id == currentUserId)
            {
                TempData["Error"] = "Không thể xóa tài khoản đang đăng nhập!";
                return RedirectToAction(nameof(Index));
            }

            var user = await _db.Users.FindAsync(id);
            if (user == null) return NotFound();
            _db.Users.Remove(user);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Đã xóa người dùng.";
            return RedirectToAction(nameof(Index));
        }

        // POST /Users/ToggleActive/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var currentUserId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
            if (id == currentUserId)
            {
                TempData["Error"] = "Không thể khóa tài khoản đang đăng nhập!";
                return RedirectToAction(nameof(Index));
            }

            var user = await _db.Users.FindAsync(id);
            if (user == null) return NotFound();
            user.IsActive = !user.IsActive;
            await _db.SaveChangesAsync();
            TempData["Success"] = user.IsActive ? "Đã kích hoạt tài khoản." : "Đã khóa tài khoản.";
            return RedirectToAction(nameof(Index));
        }

        private static UserViewModel MapToVm(User u) => new()
        {
            Id = u.Id,
            Name = u.Name,
            Email = u.Email,
            Phone = u.Phone,
            Role = u.Role,
            IsActive = u.IsActive,
            CreatedAt = u.CreatedAt,
            Avatar = u.Avatar
        };
    }
}
