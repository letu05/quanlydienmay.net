using System.ComponentModel.DataAnnotations;

namespace QuanLyDienMay_MVC.Models.Entities
{
    public class User
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = "";

        [Required, MaxLength(150)]
        public string Email { get; set; } = "";

        [Required, MaxLength(256)]
        public string PasswordHash { get; set; } = "";

        [MaxLength(20)]
        public string Phone { get; set; } = "";

        [Required, MaxLength(20)]
        public string Role { get; set; } = "customer"; // admin | staff | customer

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [MaxLength(10)]
        public string Avatar { get; set; } = "";

        // Navigation
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
