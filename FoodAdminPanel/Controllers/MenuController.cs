using FoodAdminPanel.Models.ViewModels;
using FoodAdminPanel.Repository;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace FoodAdminPanel.Controllers
{
    public class MenuController : Controller
    {
        private readonly MenuRepository _menuRepository;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<MenuController> _logger;

        public MenuController(MenuRepository menuRepository,
                              IWebHostEnvironment env,
                              ILogger<MenuController> logger)
        {
            _menuRepository = menuRepository ?? throw new ArgumentNullException(nameof(menuRepository));
            _env = env ?? throw new ArgumentNullException(nameof(env));
            _logger = logger;
        }

        // ------------------- FOOD LIST --------------------
        public async Task<IActionResult> FoodList()
        {
            try
            {
                var foods = await _menuRepository.GetAllFoodItemsAsync() ?? new List<FoodItemViewModel>();
                return View(foods);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching food list");
                return View("Error");
            }
        }

        public async Task<IActionResult> AddFood()
        {
            try
            {
                var model = new FoodItemViewModel();
                model.CategoryList = await _menuRepository.GetAllCategoriesAsync();
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading AddFood page");
                return View("Error");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddFood(FoodItemViewModel model)
        {
            try
            {
                //if (!ModelState.IsValid)
                //{
                //    model.CategoryList = await _menuRepository.GetAllCategoriesAsync();
                //    return View(model);
                //}

                if (model.ImageFile != null && model.ImageFile.Length > 0)
                {
                    using var ms = new MemoryStream();
                    await model.ImageFile.CopyToAsync(ms);
                    model.ImageData = ms.ToArray();
                }

                await _menuRepository.AddFoodItemAsync(model);

                TempData["Success"] = "Food added successfully!";
                return RedirectToAction(nameof(AddFood));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding new food item");
                TempData["Error"] = "An error occurred while adding the food item.";
                return View("Error");
            }
        }

        public async Task<IActionResult> EditFood(int id)
        {
            try
            {
                var food = await _menuRepository.GetFoodByIdAsync(id);
                if (food == null) return NotFound();

                food.CategoryList = await _menuRepository.GetAllCategoriesAsync();
                return View(food);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading edit page for FoodId={id}", id);
                TempData["Error"] = "An error occurred while loading the food item.";
                return View("Error");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditFood(FoodItemViewModel model)
        {
            try
            {
                //if (!ModelState.IsValid)
                //{
                //    model.CategoryList = await _menuRepository.GetAllCategoriesAsync();
                //    return View(model);
                //}

                if (model.ImageFile != null && model.ImageFile.Length > 0)
                {
                    using var ms = new MemoryStream();
                    await model.ImageFile.CopyToAsync(ms);
                    model.ImageData = ms.ToArray();
                }
                else
                {
                    var existing = await _menuRepository.GetFoodByIdAsync(model.FoodId);
                    model.ImageData = existing?.ImageData;
                }

                await _menuRepository.UpdateFoodItemAsync(model);

                TempData["Success"] = "Food item updated successfully!";
                return RedirectToAction(nameof(EditFood), new { id = model.FoodId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating FoodId={id}", model.FoodId);
                TempData["Error"] = "An error occurred while updating the food item.";
                return View("Error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteFood(int id)
        {
            try
            {
                await _menuRepository.DeleteFoodItemAsync(id);
                TempData["Success"] = "Food item deleted successfully!";
                return RedirectToAction(nameof(FoodList));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting FoodId={id}", id);
                TempData["Error"] = "An error occurred while deleting the food item.";
                return RedirectToAction(nameof(FoodList));
            }
        }

        // ------------------- CATEGORY SECTION --------------------
        [HttpGet]
        public async Task<IActionResult> AddCategory()
        {
            try
            {
                var list = await _menuRepository.GetAllCategoriesListAsync();
                ViewBag.CategoryList = list;
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading AddCategory page");
                TempData["Error"] = "An error occurred while loading categories.";
                return View("Error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddCategory(Category model)
        {
            try
            {
                if (!ModelState.IsValid) return View(model);

                bool result = await _menuRepository.AddCategoryAsync(model.CategoryName);

                TempData[result ? "Success" : "Error"] =
                    result ? "Category added successfully!" : "Failed to add category";

                return RedirectToAction(nameof(AddCategory));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding category");
                TempData["Error"] = "An error occurred while adding the category.";
                return View("Error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, bool status)
        {
            try
            {
                bool result = await _menuRepository.UpdateCategoryStatusAsync(id, status);
                return Json(new { success = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling category status for Id={id}", id);
                return Json(new { success = false, message = "Error updating status" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateCategoryName(int id, string name)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(name))
                    return Json(new { success = false });

                bool result = await _menuRepository.UpdateCategoryNameAsync(id, name);
                return Json(new { success = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating category name for Id={id}", id);
                return Json(new { success = false, message = "Error updating name" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            try
            {
                bool result = await _menuRepository.DeleteCategoryAsync(id);
                return Json(new { success = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting category Id={id}", id);
                return Json(new { success = false, message = "Error deleting category" });
            }
        }
    }
}
