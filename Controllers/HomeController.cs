using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyDienMay_MVC.Data;
using QuanLyDienMay_MVC.Models.ViewModels;

namespace QuanLyDienMay_MVC.Controllers
{
    [Authorize(Roles = "admin,staff")]
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var orders = await _db.Orders.Include(o => o.Items).ThenInclude(i => i.Product).ToListAsync();
            var products = await _db.Products.ToListAsync();
            var users = await _db.Users.ToListAsync();

            var doneOrders = orders.Where(o => o.Status == "done").ToList();

            var vm = new DashboardViewModel
            {
                TotalRevenue = doneOrders.Sum(o => o.Total),
                TotalOrders = orders.Count,
                TotalProducts = products.Count,
                TotalUsers = users.Count,
                PendingOrders = orders.Count(o => o.Status == "pending"),
                LowStockCount = products.Count(p => p.Stock < 5),
                RecentOrders = orders
                    .OrderByDescending(o => o.OrderDate)
                    .Take(5)
                    .Select(o => new OrderViewModel
                    {
                        Id = o.Id,
                        CustomerName = o.CustomerName,
                        Total = o.Total,
                        Status = o.Status,
                        OrderDate = o.OrderDate,
                        Items = o.Items.Select(i => new OrderItemViewModel
                        {
                            ProductId = i.ProductId,
                            ProductName = i.Product.Name,
                            UnitPrice = i.UnitPrice,
                            Quantity = i.Quantity
                        }).ToList()
                    }).ToList(),
                TopProducts = products
                    .OrderByDescending(p => p.Sold)
                    .Take(5)
                    .Select(p => new ProductViewModel
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Category = p.Category,
                        Price = p.Price,
                        Stock = p.Stock,
                        Sold = p.Sold,
                        Rating = p.Rating,
                        ImageUrl = p.ImageUrl,
                        IsFeatured = p.IsFeatured
                    }).ToList(),
                RevenueChart = new List<RevenueChartItem>
                {
                    new() { Month = "T7",  Revenue = 420000000 },
                    new() { Month = "T8",  Revenue = 580000000 },
                    new() { Month = "T9",  Revenue = 490000000 },
                    new() { Month = "T10", Revenue = 670000000 },
                    new() { Month = "T11", Revenue = 810000000 },
                    new() { Month = "T12", Revenue = doneOrders.Sum(o => o.Total) > 0 ? doneOrders.Sum(o => o.Total) : 940000000 },
                }
            };

            return View(vm);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View();
    }
}
