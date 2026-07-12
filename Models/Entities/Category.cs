using System.ComponentModel.DataAnnotations;

namespace QuanLyDienMay_MVC.Models.Entities
{
    public class Category
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = "";

        /// <summary>URL thân thiện, ví dụ: dien-thoai</summary>
        [Required, MaxLength(100)]
        public string Slug { get; set; } = "";

        /// <summary>Icon CSS class hoặc emoji, ví dụ: "📱" hoặc "bi bi-phone"</summary>
        [MaxLength(100)]
        public string Icon { get; set; } = "";

        [MaxLength(500)]
        public string ImageUrl { get; set; } = "";

        /// <summary>Danh mục cha (null = danh mục gốc)</summary>
        public int? ParentId { get; set; }

        public int DisplayOrder { get; set; } = 0;

        public bool IsActive { get; set; } = true;

        // Navigation
        public Category? Parent { get; set; }
        public ICollection<Category> Children { get; set; } = new List<Category>();
        public ICollection<Product> Products { get; set; } = new List<Product>();
        public ICollection<Brand> Brands { get; set; } = new List<Brand>();
    }
}
