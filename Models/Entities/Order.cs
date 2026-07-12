using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyDienMay_MVC.Models.Entities
{
    public class Order
    {
        [Key, MaxLength(20)]
        public string Id { get; set; } = "";

        [Required, MaxLength(100)]
        public string CustomerName { get; set; } = "";

        [MaxLength(20)]
        public string Phone { get; set; } = "";

        [MaxLength(300)]
        public string Address { get; set; } = "";

        [Column(TypeName = "decimal(18,0)")]
        public decimal Total { get; set; }

        /// <summary>Số tiền đã giảm từ khuyến mãi</summary>
        [Column(TypeName = "decimal(18,0)")]
        public decimal DiscountAmount { get; set; } = 0;

        [Required, MaxLength(20)]
        public string Status { get; set; } = "pending"; // pending|confirmed|shipping|done|cancelled

        /// <summary>Phương thức thanh toán: cod, transfer, momo, vnpay</summary>
        [MaxLength(20)]
        public string PaymentMethod { get; set; } = "cod";

        /// <summary>Mã khuyến mãi đã áp dụng (lưu lại lịch sử)</summary>
        [MaxLength(50)]
        public string? PromotionCode { get; set; }

        [MaxLength(500)]
        public string? Note { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public int? UserId { get; set; }

        // Navigation
        [ForeignKey("UserId")]
        public User? User { get; set; }

        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}
