using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using ExpenseTrackSystem.Data;
using ExpenseTrackSystem.Models;

namespace ExpenseTrackSystem.Controllers
{
    [SessionAuth]
    public class ExpenseController : Controller
    {
        private async Task<List<Category>> GetCategoriesAsync(DbConnectionFactory connectionFactory)
        {
            var categories = new List<Category>();

            using var connection = connectionFactory.CreateConnection();
            await connection.OpenAsync();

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

        private async Task<List<Expense>> GetExpensesAsync(DbConnectionFactory connectionFactory)
        {
            var expenses = new List<Expense>();

            using var connection = connectionFactory.CreateConnection();
            await connection.OpenAsync();

            // INNER JOIN brings the category name for each expense.
            string query = @"SELECT e.expense_id, e.category_id, e.title, e.amount, e.expense_date, e.notes, c.category_name
                             FROM expenses e
                             INNER JOIN categories c ON c.category_id = e.category_id
                             ORDER BY e.expense_date DESC, e.expense_id DESC";

            using var command = new MySqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                expenses.Add(new Expense
                {
                    ExpenseId = reader.GetInt32(reader.GetOrdinal("expense_id")),
                    CategoryId = reader.GetInt32(reader.GetOrdinal("category_id")),
                    Title = reader.GetString(reader.GetOrdinal("title")),
                    Amount = reader.GetDecimal(reader.GetOrdinal("amount")),
                    ExpenseDate = reader.GetDateTime(reader.GetOrdinal("expense_date")),
                    Notes = reader.IsDBNull(reader.GetOrdinal("notes")) ? "" : reader.GetString(reader.GetOrdinal("notes")),
                    CategoryName = reader.GetString(reader.GetOrdinal("category_name"))
                });
            }

            return expenses;
        }

        [HttpGet]
        public async Task<IActionResult> Index([FromServices] DbConnectionFactory connectionFactory)
        {
            var viewModel = new ExpenseViewModel
            {
                Categories = await GetCategoriesAsync(connectionFactory),
                Expenses = await GetExpensesAsync(connectionFactory)
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Expense expense, [FromServices] DbConnectionFactory connectionFactory)
        {
            if (!ModelState.IsValid)
            {
                var invalidModel = new ExpenseViewModel
                {
                    Expense = expense,
                    Categories = await GetCategoriesAsync(connectionFactory),
                    Expenses = await GetExpensesAsync(connectionFactory)
                };

                return View(invalidModel);
            }

            try
            {
                using var connection = connectionFactory.CreateConnection();
                await connection.OpenAsync();

                // Parameters keep the user input safe from SQL injection.
                string query = @"INSERT INTO expenses (category_id, title, amount, expense_date, notes)
                                 VALUES (@categoryId, @title, @amount, @expenseDate, @notes)";

                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@categoryId", expense.CategoryId);
                command.Parameters.AddWithValue("@title", expense.Title.Trim());
                command.Parameters.AddWithValue("@amount", expense.Amount);
                command.Parameters.AddWithValue("@expenseDate", expense.ExpenseDate.Date);
                command.Parameters.AddWithValue("@notes", (expense.Notes ?? "").Trim());

                await command.ExecuteNonQueryAsync();

                TempData["SuccessMessage"] = "Expense saved successfully!";
                return RedirectToAction("Index");
            }
            catch (MySqlException ex)
            {
                ModelState.AddModelError(string.Empty, "Database error: " + ex.Message);

                var errorModel = new ExpenseViewModel
                {
                    Expense = expense,
                    Categories = await GetCategoriesAsync(connectionFactory),
                    Expenses = await GetExpensesAsync(connectionFactory)
                };

                return View(errorModel);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, [FromServices] DbConnectionFactory connectionFactory)
        {
            using var connection = connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = @"SELECT expense_id, category_id, title, amount, expense_date, notes
                             FROM expenses WHERE expense_id = @id";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            using var reader = await command.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
            {
                return RedirectToAction("Index");
            }

            var viewModel = new ExpenseViewModel
            {
                IsEdit = true,
                Expense = new Expense
                {
                    ExpenseId = reader.GetInt32(reader.GetOrdinal("expense_id")),
                    CategoryId = reader.GetInt32(reader.GetOrdinal("category_id")),
                    Title = reader.GetString(reader.GetOrdinal("title")),
                    Amount = reader.GetDecimal(reader.GetOrdinal("amount")),
                    ExpenseDate = reader.GetDateTime(reader.GetOrdinal("expense_date")),
                    Notes = reader.IsDBNull(reader.GetOrdinal("notes")) ? "" : reader.GetString(reader.GetOrdinal("notes"))
                },
                Categories = await GetCategoriesAsync(connectionFactory),
                Expenses = await GetExpensesAsync(connectionFactory)
            };

            return View("Index", viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Expense expense, [FromServices] DbConnectionFactory connectionFactory)
        {
            if (!ModelState.IsValid)
            {
                var invalidModel = new ExpenseViewModel
                {
                    IsEdit = true,
                    Expense = expense,
                    Categories = await GetCategoriesAsync(connectionFactory),
                    Expenses = await GetExpensesAsync(connectionFactory)
                };

                return View("Index", invalidModel);
            }

            try
            {
                using var connection = connectionFactory.CreateConnection();
                await connection.OpenAsync();

                string query = @"UPDATE expenses
                                 SET category_id = @categoryId, title = @title, amount = @amount,
                                     expense_date = @expenseDate, notes = @notes
                                 WHERE expense_id = @id";

                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@categoryId", expense.CategoryId);
                command.Parameters.AddWithValue("@title", expense.Title.Trim());
                command.Parameters.AddWithValue("@amount", expense.Amount);
                command.Parameters.AddWithValue("@expenseDate", expense.ExpenseDate.Date);
                command.Parameters.AddWithValue("@notes", (expense.Notes ?? "").Trim());
                command.Parameters.AddWithValue("@id", expense.ExpenseId);

                await command.ExecuteNonQueryAsync();

                TempData["SuccessMessage"] = "Expense updated successfully!";
                return RedirectToAction("Index");
            }
            catch (MySqlException ex)
            {
                ModelState.AddModelError(string.Empty, "Database error: " + ex.Message);

                var errorModel = new ExpenseViewModel
                {
                    IsEdit = true,
                    Expense = expense,
                    Categories = await GetCategoriesAsync(connectionFactory),
                    Expenses = await GetExpensesAsync(connectionFactory)
                };

                return View("Index", errorModel);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int expenseId, [FromServices] DbConnectionFactory connectionFactory)
        {
            try
            {
                using var connection = connectionFactory.CreateConnection();
                await connection.OpenAsync();

                string query = "DELETE FROM expenses WHERE expense_id = @id";
                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", expenseId);

                await command.ExecuteNonQueryAsync();

                TempData["SuccessMessage"] = "Expense deleted successfully!";
            }
            catch (MySqlException ex)
            {
                TempData["ErrorMessage"] = "Database error: " + ex.Message;
            }

            return RedirectToAction("Index");
        }
    }
}
