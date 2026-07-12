using Microsoft.EntityFrameworkCore;
using QuanLyDienMay_MVC.Models.Entities;

namespace QuanLyDienMay_MVC.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // ── Entities gốc ──────────────────────────────────────────────
        public DbSet<User> Users => Set<User>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();

        // ── Entities mới ──────────────────────────────────────────────
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Brand> Brands => Set<Brand>();
        public DbSet<ProductReview> ProductReviews => Set<ProductReview>();
        public DbSet<Promotion> Promotions => Set<Promotion>();
        public DbSet<ShippingAddress> ShippingAddresses => Set<ShippingAddress>();
        public DbSet<Wishlist> Wishlists => Set<Wishlist>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── Unique constraints ────────────────────────────────────
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email).IsUnique();

            modelBuilder.Entity<Product>()
                .HasIndex(p => p.Sku).IsUnique();

            modelBuilder.Entity<Category>()
                .HasIndex(c => c.Slug).IsUnique();

            modelBuilder.Entity<Brand>()
                .HasIndex(b => b.Slug).IsUnique();

            modelBuilder.Entity<Promotion>()
                .HasIndex(p => p.Code).IsUnique();

            // ── Wishlist: 1 user không tim cùng 1 sản phẩm 2 lần ─────
            modelBuilder.Entity<Wishlist>()
                .HasIndex(w => new { w.UserId, w.ProductId }).IsUnique();

            // ── Category (self-referencing) ───────────────────────────
            modelBuilder.Entity<Category>()
                .HasOne(c => c.Parent)
                .WithMany(c => c.Children)
                .HasForeignKey(c => c.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            // ── Brand ↔ Category (many-to-many) ──────────────────────
            modelBuilder.Entity<Brand>()
                .HasMany(b => b.Categories)
                .WithMany(c => c.Brands)
                .UsingEntity(j => j.ToTable("BrandCategory"));

            // ── Product → Category ────────────────────────────────────
            modelBuilder.Entity<Product>()
                .HasOne(p => p.CategoryNav)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            // ── Product → Brand ───────────────────────────────────────
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Brand)
                .WithMany(b => b.Products)
                .HasForeignKey(p => p.BrandId)
                .OnDelete(DeleteBehavior.SetNull);

            // ── Order → User (optional) ───────────────────────────────
            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            // ── OrderItem → Order ─────────────────────────────────────
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.Items)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // ── OrderItem → Product ───────────────────────────────────
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // ── ProductReview → Product ───────────────────────────────
            modelBuilder.Entity<ProductReview>()
                .HasOne(r => r.Product)
                .WithMany(p => p.Reviews)
                .HasForeignKey(r => r.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // ── ProductReview → User (optional) ──────────────────────
            modelBuilder.Entity<ProductReview>()
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            // ── ShippingAddress → User ────────────────────────────────
            modelBuilder.Entity<ShippingAddress>()
                .HasOne(a => a.User)
                .WithMany()
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // ── Wishlist → User ───────────────────────────────────────
            modelBuilder.Entity<Wishlist>()
                .HasOne(w => w.User)
                .WithMany()
                .HasForeignKey(w => w.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // ── Wishlist → Product ────────────────────────────────────
            modelBuilder.Entity<Wishlist>()
                .HasOne(w => w.Product)
                .WithMany(p => p.WishlistItems)
                .HasForeignKey(w => w.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
