using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace FoodAdminPanel.Models.ViewModels
{
    public class FoodItemViewModel
    {
        public int FoodId { get; set; }

        [Required(ErrorMessage = "Food name is required")]
        public string FoodName { get; set; } = string.Empty;

        // Optional display field
        public string? Category { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(1, 9999, ErrorMessage = "Price must be between 1 and 9999")]
        public decimal Price { get; set; }

        // Nullable description
        public string? Description { get; set; }

        public bool IsAvailable { get; set; } = true;

        [Required(ErrorMessage = "Category is required")]
        public int CategoryId { get; set; }

        // Nullable list, initialized to empty list to avoid null reference in view
        public List<SelectListItem> CategoryList { get; set; } = new List<SelectListItem>();

        [Required(ErrorMessage = "Category name is required")]
        public string CategoryName { get; set; } = string.Empty;

        // Nullable uploaded file for edit scenarios
        public IFormFile? ImageFile { get; set; }

        // Nullable image byte array for DB storage
        public byte[]? ImageData { get; set; }
    }

    public class Category
    {
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Category name is required")]
        public string CategoryName { get; set; } = string.Empty;

        public bool Status { get; set; } = true;
    }
}
