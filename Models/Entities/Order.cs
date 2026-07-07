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

        [Required, MaxLength(20)]
        public string Status { get; set; } = "pending"; // pending|confirmed|shipping|done|cancelled

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public int? UserId { get; set; }

        // Navigation
        [ForeignKey("UserId")]
        public User? User { get; set; }

        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}
