using System;
using System.ComponentModel.DataAnnotations;

namespace MayaAutoInventory.Models
{
    public class User
    {
        [Key]
        public int UserID { get; set; }

        [Required, MaxLength(150)]
        public string FullName { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required, MaxLength(255)]
        public string PasswordHash { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Role { get; set; } = "Viewer"; // Admin / Warehouse / Sales / Viewer

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? LastLogin { get; set; }
    }
}
