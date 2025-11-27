using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodAdminPanel.Models
{
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }

        [Required, StringLength(50)]
        public string Username { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required, StringLength(20)]
        public string Role { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // ✅ Navigation property (One-to-One)
        public UserMaster UserMaster { get; set; }
    }
}
