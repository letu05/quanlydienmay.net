using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyDienMay_MVC.Data;
using QuanLyDienMay_MVC.Models.ViewModels;

namespace QuanLyDienMay_MVC.Controllers
{
    [Authorize(Roles = "admin,staff")]
    public class OrdersController : Controller
    {
        private readonly AppDbContext _db;
        public OrdersController(AppDbContext db) { _db = db; }

        // GET /Orders
        public async Task<IActionResult> Index(string status = "all", string search = "")
        {
            var query = _db.Orders
                .Include(o => o.Items).ThenInclude(i => i.Product)
                .Include(o => o.User)
                .AsQueryable();

            if (status != "all")
                query = query.Where(o => o.Status == status);

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(o => o.CustomerName.Contains(search) || o.Id.Contains(search));

            var orders = await query.OrderByDescending(o => o.OrderDate).ToListAsync();
            var all = await _db.Orders.ToListAsync();

            var vm = new OrderListViewModel
            {
                Orders = orders.Select(MapToVm),
                StatusFilter = status,
                SearchTerm = search,
                TotalCount = all.Count,
                PendingCount = all.Count(o => o.Status == "pending"),
                ShippingCount = all.Count(o => o.Status == "shipping"),
                TotalRevenue = all.Where(o => o.Status == "done").Sum(o => o.Total)
            };

            return View(vm);
        }

        // GET /Orders/Detail/DH-001
        public async Task<IActionResult> Detail(string id)
        {
            var order = await _db.Orders
                .Include(o => o.Items).ThenInclude(i => i.Product)
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();
            return View(MapToVm(order));
        }

        // POST /Orders/UpdateStatus
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(string id, string status)
        {
            var order = await _db.Orders.FindAsync(id);
            if (order == null) return NotFound();

            order.Status = status;
            await _db.SaveChangesAsync();
            TempData["Success"] = "Cập nhật trạng thái thành công!";
            return RedirectToAction(nameof(Detail), new { id });
        }

        // GET /Orders/MyOrders – Khách hàng xem đơn của mình
        [Authorize]
        public async Task<IActionResult> MyOrders()
        {
            var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized();

            var orders = await _db.Orders
                .Include(o => o.Items).ThenInclude(i => i.Product)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders.Select(MapToVm));
        }

        private static OrderViewModel MapToVm(Models.Entities.Order o) => new()
        {
            Id = o.Id,
            CustomerName = o.CustomerName,
            Phone = o.Phone,
            Address = o.Address,
            Total = o.Total,
            Status = o.Status,
            OrderDate = o.OrderDate,
            UserId = o.UserId,
            UserName = o.User?.Name,
            Items = o.Items.Select(i => new OrderItemViewModel
            {
                ProductId = i.ProductId,
                ProductName = i.Product?.Name ?? "",
                ProductImage = i.Product?.ImageUrl ?? "",
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity
            }).ToList()
        };
    }
}
