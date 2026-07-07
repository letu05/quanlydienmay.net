using System.ComponentModel.DataAnnotations;

namespace QuanLyDienMay_MVC.Models.ViewModels
{
    public class UserViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        [MaxLength(100)]
        [Display(Name = "Họ và tên")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; } = "";

        [Display(Name = "Mật khẩu")]
        [MinLength(6, ErrorMessage = "Ít nhất 6 ký tự")]
        public string? Password { get; set; }

        [MaxLength(20)]
        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; } = "";

        [Required]
        [Display(Name = "Vai trò")]
        public string Role { get; set; } = "customer";

        [Display(Name = "Trạng thái")]
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; }
        public string Avatar { get; set; } = "";
    }

    public class UserListViewModel
    {
        public IEnumerable<UserViewModel> Users { get; set; } = new List<UserViewModel>();
        public string RoleFilter { get; set; } = "all";
        public string SearchTerm { get; set; } = "";
        public int AdminCount { get; set; }
        public int StaffCount { get; set; }
        public int CustomerCount { get; set; }
        public int ActiveCount { get; set; }
    }

    public class DashboardViewModel
    {
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public int TotalProducts { get; set; }
        public int TotalUsers { get; set; }
        public int PendingOrders { get; set; }
        public int LowStockCount { get; set; }
        public List<OrderViewModel> RecentOrders { get; set; } = new();
        public List<ProductViewModel> TopProducts { get; set; } = new();
        public List<RevenueChartItem> RevenueChart { get; set; } = new();
    }

    public class RevenueChartItem
    {
        public string Month { get; set; } = "";
        public decimal Revenue { get; set; }
    }
}
