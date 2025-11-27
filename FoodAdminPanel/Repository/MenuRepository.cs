using FoodAdminPanel.Models.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace FoodAdminPanel.Repository
{
    public class MenuRepository
    {
        private readonly string _connectionString;

        public MenuRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new ArgumentNullException(nameof(configuration), "Connection string not found.");
        }

        // ==========================
        // 1️⃣ Get All Food Items
        // ==========================
        public async Task<List<FoodItemViewModel>> GetAllFoodItemsAsync()
        {
            var list = new List<FoodItemViewModel>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_GetAllFoodItems", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    await conn.OpenAsync();
                    using var reader = await cmd.ExecuteReaderAsync();
                    while (await reader.ReadAsync())
                    {
                        list.Add(new FoodItemViewModel
                        {
                            FoodId = reader["FoodId"] != DBNull.Value ? (int)reader["FoodId"] : 0,
                            FoodName = reader["FoodName"]?.ToString() ?? "",
                            Category = reader["Category"]?.ToString() ?? "",
                            Description = reader["Description"]?.ToString() ?? "",
                            Price = reader["Price"] != DBNull.Value ? Convert.ToDecimal(reader["Price"]) : 0,
                            ImageData = reader["ImageData"] != DBNull.Value ? (byte[])reader["ImageData"] : null, // Changed
                            IsAvailable = reader["IsAvailable"] != DBNull.Value ? (bool)reader["IsAvailable"] : false
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching food items", ex);
            }

            return list;
        }


        // ==========================
        // 2️⃣ Add New Food Item
        // ==========================
        public async Task AddFoodItemAsync(FoodItemViewModel model)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_AddFoodItem", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@FoodName", model.FoodName);
                cmd.Parameters.AddWithValue("@CategoryId", model.CategoryId);
                cmd.Parameters.AddWithValue("@Description", model.Description ?? "");
                cmd.Parameters.AddWithValue("@Price", model.Price);
                cmd.Parameters.AddWithValue("@ImageData", model.ImageData ?? (object)DBNull.Value); // Changed
                cmd.Parameters.AddWithValue("@IsAvailable", model.IsAvailable);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }



        // ==========================
        // 3️⃣ Get Food by ID (For Edit)
        // ==========================
        public async Task<FoodItemViewModel?> GetFoodByIdAsync(int id)
        {
            FoodItemViewModel? food = null;

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_GetFoodById", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FoodId", id);

                    await conn.OpenAsync();
                    using var reader = await cmd.ExecuteReaderAsync();
                    if (await reader.ReadAsync())
                    {
                        food = new FoodItemViewModel
                        {
                            FoodId = reader["FoodId"] != DBNull.Value ? (int)reader["FoodId"] : 0,
                            FoodName = reader["FoodName"]?.ToString() ?? "",
                            Category = reader["Category"]?.ToString() ?? "",
                            Description = reader["Description"]?.ToString() ?? "",
                            Price = reader["Price"] != DBNull.Value ? Convert.ToDecimal(reader["Price"]) : 0,
                            ImageData = reader["ImageData"] != DBNull.Value ? (byte[])reader["ImageData"] : null, // Changed
                            IsAvailable = reader["IsAvailable"] != DBNull.Value ? (bool)reader["IsAvailable"] : false
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching food item by ID", ex);
            }

            return food;
        }


        // ==========================
        // 4️⃣ Update Food Item
        // ==========================
        public async Task UpdateFoodItemAsync(FoodItemViewModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_UpdateFoodItem", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@FoodId", model.FoodId);
                    cmd.Parameters.AddWithValue("@FoodName", model.FoodName ?? "");
                    cmd.Parameters.AddWithValue("@CategoryId", model.CategoryId);
                    cmd.Parameters.AddWithValue("@Description", model.Description ?? "");
                    cmd.Parameters.AddWithValue("@Price", model.Price);
                    cmd.Parameters.AddWithValue("@ImageData", model.ImageData ?? (object)DBNull.Value); // Changed
                    cmd.Parameters.AddWithValue("@IsAvailable", model.IsAvailable);

                    await conn.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating food item", ex);
            }
        }


        // ==========================
        // 5️⃣ Delete Food Item
        // ==========================
        public async Task DeleteFoodItemAsync(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_DeleteFoodItem", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FoodId", id);

                    await conn.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting food item", ex);
            }
        }
        public async Task<bool> AddCategoryAsync(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
                throw new ArgumentException("Category name required", nameof(categoryName));

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_AddCategory", conn))
                {
                   // cmd.CommandType = CommandType.Stored_PROCEDURE; // <-- note: fixed below
                    // Note: some SQL clients are case-insensitive; if you get compile error change to CommandType.StoredProcedure
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@CategoryName", categoryName);
                    cmd.Parameters.AddWithValue("@Status", true);

                    await conn.OpenAsync();
                    int rows = await cmd.ExecuteNonQueryAsync();
                    return rows > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding category", ex);
            }
        }
        public async Task<List<Category>> GetAllCategoriesListAsync()
        {
            List<Category> categories = new List<Category>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_GetAllCategories", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        categories.Add(new Category
                        {
                            CategoryId = Convert.ToInt32(reader["CategoryId"]),
                            CategoryName = reader["CategoryName"].ToString(),
                            Status = Convert.ToBoolean(reader["Status"])
                        });
                    }
                }
            }

            return categories;
        }
        public async Task<bool> UpdateCategoryStatusAsync(int id, bool status)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_UpdateCategoryStatus", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CategoryId", id);
                cmd.Parameters.AddWithValue("@Status", status);
                await conn.OpenAsync();
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
        }

        public async Task<bool> UpdateCategoryNameAsync(int id, string name)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_UpdateCategoryName", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CategoryId", id);
                cmd.Parameters.AddWithValue("@CategoryName", name);
                await conn.OpenAsync();
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_DeleteCategory", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CategoryId", id);
                await conn.OpenAsync();
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
        }


        public async Task<List<SelectListItem>> GetAllCategoriesAsync()
        {
            var list = new List<SelectListItem>();

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand("SELECT CategoryId, CategoryName FROM Categories WHERE Status = 1", conn))
                {
                    await conn.OpenAsync();
                    using var reader = await cmd.ExecuteReaderAsync();

                    while (await reader.ReadAsync())
                    {
                        list.Add(new SelectListItem
                        {
                            Value = reader["CategoryId"]?.ToString() ?? "",
                            Text = reader["CategoryName"]?.ToString() ?? ""
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                // Optionally log the exception here using ILogger
                throw new Exception("Error fetching categories", ex);
            }

            return list;
        }


    }
}
