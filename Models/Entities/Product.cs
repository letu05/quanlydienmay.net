using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyDienMay_MVC.Models.Entities
{
    public class Product
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Name { get; set; } = "";

        [Required, MaxLength(50)]
        public string Category { get; set; } = "";

        [Column(TypeName = "decimal(18,0)")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18,0)")]
        public decimal? OriginalPrice { get; set; }

        public int Stock { get; set; }

        [Required, MaxLength(50)]
        public string Sku { get; set; } = "";

        public string Description { get; set; } = "";

        [MaxLength(500)]
        public string ImageUrl { get; set; } = "";

        public bool IsFeatured { get; set; }

        public double Rating { get; set; } = 5.0;

        public int Sold { get; set; }

        // Navigation
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
