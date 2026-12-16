using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using ExpenseTrackSystem.Data;
using ExpenseTrackSystem.Models;

namespace ExpenseTrackSystem.Controllers
{
    [SessionAuth]
    public class HomeController : Controller
    {
        public async Task<IActionResult> Index([FromServices] DbConnectionFactory connectionFactory)
        {
            var viewModel = new DashboardViewModel();

            try
            {
                using var connection = connectionFactory.CreateConnection();
                await connection.OpenAsync();

                // Summary numbers for the dashboard cards.
                using (var countCommand = new MySqlCommand("SELECT COUNT(*) FROM expenses", connection))
                {
                    viewModel.TotalExpenses = Convert.ToInt32(await countCommand.ExecuteScalarAsync());
                }

                using (var sumCommand = new MySqlCommand("SELECT COALESCE(SUM(amount), 0) FROM expenses", connection))
                {
                    viewModel.TotalAmount = Convert.ToDecimal(await sumCommand.ExecuteScalarAsync());
                }

                using (var categoryCommand = new MySqlCommand("SELECT COUNT(*) FROM categories", connection))
                {
                    viewModel.TotalCategories = Convert.ToInt32(await categoryCommand.ExecuteScalarAsync());
                }

                // Latest 5 expenses for the recent list.
                string recentQuery = @"SELECT e.expense_id, e.category_id, e.title, e.amount, e.expense_date, e.notes, c.category_name
                                       FROM expenses e
                                       INNER JOIN categories c ON c.category_id = e.category_id
                                       ORDER BY e.expense_date DESC, e.expense_id DESC
                                       LIMIT 5";

                using var recentCommand = new MySqlCommand(recentQuery, connection);
                using var reader = await recentCommand.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    viewModel.RecentExpenses.Add(new Expense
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
            }
            catch (MySqlException)
            {
                // If database is not ready, show the dashboard with empty values.
            }

            return View(viewModel);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
