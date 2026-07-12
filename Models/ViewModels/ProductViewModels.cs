using System.ComponentModel.DataAnnotations;

namespace QuanLyDienMay_MVC.Models.ViewModels
{
    // ── Product card / form ViewModel ─────────────────────────────────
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

        // ── Thêm từ entities Brand / Category / Review ────────────────
        public int? CategoryId { get; set; }
        public int? BrandId { get; set; }
        public string? BrandName { get; set; }
        public string? BrandLogo { get; set; }
        public string? CategorySlug { get; set; }
        public string? CategoryIcon { get; set; }
        public int ReviewCount { get; set; }
        public bool IsWishlisted { get; set; }

        // Tỷ lệ giảm giá
        public int DiscountPercent => OriginalPrice.HasValue && OriginalPrice > 0
            ? (int)((1 - (double)Price / (double)OriginalPrice.Value) * 100)
            : 0;
    }

    // ── Admin list ViewModel ──────────────────────────────────────────
    public class ProductListViewModel
    {
        public IEnumerable<ProductViewModel> Products { get; set; } = new List<ProductViewModel>();
        public string SearchTerm { get; set; } = "";
        public string Category { get; set; } = "Tất cả";
        public List<string> Categories { get; set; } = new();
        public int TotalCount { get; set; }
        public int LowStockCount { get; set; }
    }

    // ── Store index ViewModel ─────────────────────────────────────────
    public class StoreIndexViewModel
    {
        public IEnumerable<ProductViewModel> Products { get; set; } = new List<ProductViewModel>();

        // Filters
        public string SearchTerm { get; set; } = "";
        public string SelectedCategory { get; set; } = "Tất cả";
        public int? SelectedBrandId { get; set; }
        public decimal MinPrice { get; set; } = 0;
        public decimal MaxPrice { get; set; } = 100_000_000;
        public decimal AbsMax { get; set; } = 100_000_000;

        // Filter options từ DB
        public List<CategoryNavItem> Categories { get; set; } = new();
        public List<BrandFilterItem> Brands { get; set; } = new();
        public List<PromotionBannerItem> Promotions { get; set; } = new();

        public int TotalCount { get; set; }
    }

    public class CategoryNavItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Slug { get; set; } = "";
        public string Icon { get; set; } = "";
        public int ProductCount { get; set; }
    }

    public class BrandFilterItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string LogoUrl { get; set; } = "";
        public int ProductCount { get; set; }
    }

    public class PromotionBannerItem
    {
        public string Code { get; set; } = "";
        public string Description { get; set; } = "";
        public string DiscountType { get; set; } = "";
        public decimal DiscountValue { get; set; }
    }

    // ── Store detail ViewModel ────────────────────────────────────────
    public class StoreDetailViewModel
    {
        public ProductViewModel Product { get; set; } = new();
        public List<ProductReviewItem> Reviews { get; set; } = new();
        public List<ProductViewModel> RelatedProducts { get; set; } = new();
        public double AverageRating => Reviews.Any() ? Reviews.Average(r => r.Rating) : Product.Rating;
        public int ReviewCount => Reviews.Count;
    }

    public class ProductReviewItem
    {
        public string ReviewerName { get; set; } = "";
        public int Rating { get; set; }
        public string Comment { get; set; } = "";
        public DateTime CreatedAt { get; set; }
    }
}
