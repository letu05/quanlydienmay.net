using System.ComponentModel.DataAnnotations;

namespace QuanLyDienMay_MVC.Models.ViewModels
{
    public class ProductViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm")]
        [MaxLength(200)]
        [Display(Name = "Tên sản phẩm")]
        public string Name { get; set; } = "";

        [Required]
        [Display(Name = "Danh mục")]
        public string Category { get; set; } = "Điện thoại";

        [Required(ErrorMessage = "Vui lòng nhập giá bán")]
        [Range(1, double.MaxValue, ErrorMessage = "Giá bán phải lớn hơn 0")]
        [Display(Name = "Giá bán (₫)")]
        public decimal Price { get; set; }

        [Display(Name = "Giá gốc (₫)")]
        public decimal? OriginalPrice { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        [Display(Name = "Tồn kho")]
        public int Stock { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã SKU")]
        [MaxLength(50)]
        [Display(Name = "Mã SKU")]
        public string Sku { get; set; } = "";

        [Display(Name = "Mô tả")]
        public string Description { get; set; } = "";

        [Display(Name = "URL hình ảnh")]
        public string ImageUrl { get; set; } = "";

        [Display(Name = "Sản phẩm nổi bật")]
        public bool IsFeatured { get; set; }

        public double Rating { get; set; } = 5.0;
        public int Sold { get; set; }
    }

    public class ProductListViewModel
    {
        public IEnumerable<ProductViewModel> Products { get; set; } = new List<ProductViewModel>();
        public string SearchTerm { get; set; } = "";
        public string Category { get; set; } = "Tất cả";
        public List<string> Categories { get; set; } = new();
        public int TotalCount { get; set; }
        public int LowStockCount { get; set; }
    }
}
