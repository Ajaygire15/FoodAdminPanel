using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodAdminPanel.Models
{
    public class UserMaster
    {
        [Key]
        public int UserMasterId { get; set; }

        public int UserId { get; set; }

        [StringLength(50)]
        public string? FirstName { get; set; }

        [StringLength(50)]
        public string? MiddleName { get; set; }

        [StringLength(50)]
        public string? LastName { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [StringLength(15)]
        public string? Mobile { get; set; }

        [StringLength(200)]
        public string? Address { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [StringLength(300)]
        public string? ProfileImagePath { get; set; }  // ✅ This is safe to keep

        [ForeignKey("UserId")]
        public User? User { get; set; }
        public string FullName { get; internal set; }
    }
}
