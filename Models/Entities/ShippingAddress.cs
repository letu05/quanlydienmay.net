using System.ComponentModel.DataAnnotations;

namespace QuanLyDienMay_MVC.Models.Entities
{
    public class ShippingAddress
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        [Required, MaxLength(100)]
        public string ReceiverName { get; set; } = "";

        [Required, MaxLength(20)]
        public string Phone { get; set; } = "";

        [Required, MaxLength(100)]
        public string Province { get; set; } = "";  // Tỉnh/Thành phố

        [Required, MaxLength(100)]
        public string District { get; set; } = "";  // Quận/Huyện

        [Required, MaxLength(100)]
        public string Ward { get; set; } = "";      // Phường/Xã

        [Required, MaxLength(300)]
        public string StreetAddress { get; set; } = ""; // Số nhà, tên đường

        /// <summary>Địa chỉ mặc định khi thanh toán</summary>
        public bool IsDefault { get; set; } = false;

        // Navigation
        public User User { get; set; } = null!;
    }
}
