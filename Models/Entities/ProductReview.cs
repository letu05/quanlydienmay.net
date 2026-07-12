using System.ComponentModel.DataAnnotations;

namespace QuanLyDienMay_MVC.Models.Entities
{
    public class ProductReview
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        /// <summary>Null nếu là khách vãng lai chưa đăng ký tài khoản</summary>
        public int? UserId { get; set; }

        [Required, MaxLength(100)]
        public string ReviewerName { get; set; } = "";

        /// <summary>Số sao: 1–5</summary>
        [Range(1, 5)]
        public int Rating { get; set; } = 5;

        [MaxLength(1000)]
        public string Comment { get; set; } = "";

        /// <summary>Admin duyệt trước khi hiển thị</summary>
        public bool IsApproved { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation
        public Product Product { get; set; } = null!;
        public User? User { get; set; }
    }
}
