using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyDienMay_MVC.Models.Entities
{
    public class Promotion
    {
        public int Id { get; set; }

        /// <summary>Mã coupon, ví dụ: SALE10, GIAM50K</summary>
        [Required, MaxLength(50)]
        public string Code { get; set; } = "";

        [MaxLength(300)]
        public string Description { get; set; } = "";

        /// <summary>"percent" = giảm theo %, "fixed" = giảm số tiền cố định</summary>
        [Required, MaxLength(20)]
        public string DiscountType { get; set; } = "percent"; // percent | fixed

        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountValue { get; set; }

        /// <summary>Giá trị đơn hàng tối thiểu để áp dụng mã</summary>
        [Column(TypeName = "decimal(18,0)")]
        public decimal MinOrderValue { get; set; } = 0;

        /// <summary>Giảm tối đa (null = không giới hạn, dùng cho loại percent)</summary>
        [Column(TypeName = "decimal(18,0)")]
        public decimal? MaxDiscount { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        /// <summary>Số lượt sử dụng tối đa (-1 = không giới hạn)</summary>
        public int UsageLimit { get; set; } = -1;

        /// <summary>Đã sử dụng bao nhiêu lượt</summary>
        public int UsedCount { get; set; } = 0;

        public bool IsActive { get; set; } = true;
    }
}
