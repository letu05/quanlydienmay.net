using System.ComponentModel.DataAnnotations;

namespace QuanLyDienMay_MVC.Models.ViewModels
{
    public class OrderItemViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = "";
        public string ProductImage { get; set; } = "";
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal Subtotal => UnitPrice * Quantity;
    }

    public class OrderViewModel
    {
        public string Id { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập tên khách hàng")]
        [Display(Name = "Tên khách hàng")]
        public string CustomerName { get; set; } = "";

        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ")]
        [Display(Name = "Địa chỉ giao hàng")]
        public string Address { get; set; } = "";

        public decimal Total { get; set; }

        [Display(Name = "Trạng thái")]
        public string Status { get; set; } = "pending";

        public DateTime OrderDate { get; set; }

        public int? UserId { get; set; }
        public string? UserName { get; set; }

        public List<OrderItemViewModel> Items { get; set; } = new();
    }

    public class OrderListViewModel
    {
        public IEnumerable<OrderViewModel> Orders { get; set; } = new List<OrderViewModel>();
        public string StatusFilter { get; set; } = "all";
        public string SearchTerm { get; set; } = "";
        public int TotalCount { get; set; }
        public int PendingCount { get; set; }
        public int ShippingCount { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tên người nhận")]
        [Display(Name = "Họ và tên")]
        public string CustomerName { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ")]
        [Display(Name = "Địa chỉ giao hàng")]
        public string Address { get; set; } = "";

        public List<OrderItemViewModel> CartItems { get; set; } = new();
        public decimal Total { get; set; }
    }
}
