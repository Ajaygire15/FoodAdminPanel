using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace FoodAdminPanel.Models
{
    public class FoodItem
    {
        [Key]
        public int FoodId { get; set; }

        [Required(ErrorMessage = "Food name is required")]
        [StringLength(100)]
        public string FoodName { get; set; }

        [Required(ErrorMessage = "Please select a category")]
        public string Category { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(1, 9999, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        public string? ImagePath { get; set; }

        public bool IsAvailable { get; set; } = true;

        [NotMapped]
        public IFormFile? ImageFile { get; set; }
    }
}
