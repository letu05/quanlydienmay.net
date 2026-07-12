using System.ComponentModel.DataAnnotations;

namespace QuanLyDienMay_MVC.Models.Entities
{
    public class Brand
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = "";

        /// <summary>URL thân thiện, ví dụ: apple, samsung</summary>
        [Required, MaxLength(100)]
        public string Slug { get; set; } = "";

        [MaxLength(500)]
        public string LogoUrl { get; set; } = "";

        [MaxLength(100)]
        public string Country { get; set; } = "";

        public bool IsActive { get; set; } = true;

        // Navigation
        public ICollection<Product> Products { get; set; } = new List<Product>();
        public ICollection<Category> Categories { get; set; } = new List<Category>();
    }
}
