using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using ExpenseTrackSystem.Data;
using ExpenseTrackSystem.Models;

namespace ExpenseTrackSystem.Controllers
{
    // Handles all category actions: list, create, edit and delete.
    public class CategoryController : Controller
    {
        // Helper method that reads all categories from the database.
        private async Task<List<Category>> GetCategoriesAsync(DbConnectionFactory connectionFactory)
        {
            var categories = new List<Category>();

            using var connection = connectionFactory.CreateConnection();
            await connection.OpenAsync();

            // Parameterized query is not needed here because there is no user input.
            string query = "SELECT category_id, category_name FROM categories ORDER BY category_name";

            using var command = new MySqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                categories.Add(new Category
                {
                    CategoryId = reader.GetInt32(reader.GetOrdinal("category_id")),
                    CategoryName = reader.GetString(reader.GetOrdinal("category_name"))
                });
            }

            return categories;
        }

        // GET: shows the category page with the form and the table.
        [HttpGet]
        public async Task<IActionResult> Index([FromServices] DbConnectionFactory connectionFactory)
        {
            var viewModel = new CategoryViewModel
            {
                Categories = await GetCategoriesAsync(connectionFactory)
            };

            return View(viewModel);
        }

        // POST: saves a new category.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Category category, [FromServices] DbConnectionFactory connectionFactory)
        {
            // If validation failed, show the form again with error messages.
            if (!ModelState.IsValid)
            {
                var invalidModel = new CategoryViewModel
                {
                    Category = category,
                    Categories = await GetCategoriesAsync(connectionFactory)
                };

                return View(invalidModel);
            }

            try
            {
                using var connection = connectionFactory.CreateConnection();
                await connection.OpenAsync();

                // @name is a parameter, so the user input is safe.
                string query = "INSERT INTO categories (category_name) VALUES (@name)";

                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@name", category.CategoryName.Trim());

                await command.ExecuteNonQueryAsync();

                TempData["SuccessMessage"] = "Category saved successfully!";
                return RedirectToAction("Index");
            }
            catch (MySqlException ex)
            {
                // Error 1062 means the category name already exists (UNIQUE column).
                if (ex.Number == 1062)
                {
                    ModelState.AddModelError("Category.CategoryName", "This category name already exists.");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Database error: " + ex.Message);
                }

                var errorModel = new CategoryViewModel
                {
                    Category = category,
                    Categories = await GetCategoriesAsync(connectionFactory)
                };

                return View(errorModel);
            }
        }

        // GET: loads one category into the form for editing.
        [HttpGet]
        public async Task<IActionResult> Edit(int id, [FromServices] DbConnectionFactory connectionFactory)
        {
            using var connection = connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = "SELECT category_id, category_name FROM categories WHERE category_id = @id";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            using var reader = await command.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
            {
                return RedirectToAction("Index");
            }

            var viewModel = new CategoryViewModel
            {
                IsEdit = true,
                Category = new Category
                {
                    CategoryId = reader.GetInt32(reader.GetOrdinal("category_id")),
                    CategoryName = reader.GetString(reader.GetOrdinal("category_name"))
                },
                Categories = await GetCategoriesAsync(connectionFactory)
            };

            return View("Index", viewModel);
        }

        // POST: saves the changes of an existing category.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Category category, [FromServices] DbConnectionFactory connectionFactory)
        {
            if (!ModelState.IsValid)
            {
                var invalidModel = new CategoryViewModel
                {
                    IsEdit = true,
                    Category = category,
                    Categories = await GetCategoriesAsync(connectionFactory)
                };

                return View("Index", invalidModel);
            }

            try
            {
                using var connection = connectionFactory.CreateConnection();
                await connection.OpenAsync();

                string query = "UPDATE categories SET category_name = @name WHERE category_id = @id";

                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@name", category.CategoryName.Trim());
                command.Parameters.AddWithValue("@id", category.CategoryId);

                await command.ExecuteNonQueryAsync();

                TempData["SuccessMessage"] = "Category updated successfully!";
                return RedirectToAction("Index");
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    ModelState.AddModelError("Category.CategoryName", "This category name already exists.");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Database error: " + ex.Message);
                }

                var errorModel = new CategoryViewModel
                {
                    IsEdit = true,
                    Category = category,
                    Categories = await GetCategoriesAsync(connectionFactory)
                };

                return View("Index", errorModel);
            }
        }

        // POST: deletes a category.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int categoryId, [FromServices] DbConnectionFactory connectionFactory)
        {
            try
            {
                using var connection = connectionFactory.CreateConnection();
                await connection.OpenAsync();

                string query = "DELETE FROM categories WHERE category_id = @id";
                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", categoryId);

                await command.ExecuteNonQueryAsync();

                TempData["SuccessMessage"] = "Category deleted successfully!";
            }
            catch (MySqlException ex)
            {
                // Error 1451 means the category is used by expenses (foreign key).
                if (ex.Number == 1451)
                {
                    TempData["ErrorMessage"] = "Cannot delete this category because it is used by expenses.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Database error: " + ex.Message;
                }
            }

            return RedirectToAction("Index");
        }
    }
}
