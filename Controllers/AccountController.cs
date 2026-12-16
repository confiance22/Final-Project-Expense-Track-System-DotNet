using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using ExpenseTrackSystem.Data;
using ExpenseTrackSystem.Models;

namespace ExpenseTrackSystem.Controllers
{
    public class AccountController : Controller
    {
        // GET: login page
        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetInt32("UserId") != null)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        // POST: check email and password
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, [FromServices] DbConnectionFactory connectionFactory)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            using var connection = connectionFactory.CreateConnection();
            await connection.OpenAsync();

            string query = "SELECT user_id, full_name, email, password_hash, password_salt FROM users WHERE email = @email";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@email", model.Email.Trim().ToLower());

            using var reader = await command.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
            {
                ModelState.AddModelError(string.Empty, "No account found with that email.");
                return View(model);
            }

            string salt = reader.GetString("password_salt");
            string hash = reader.GetString("password_hash");

            if (!PasswordHelper.Verify(model.Password, salt, hash))
            {
                ModelState.AddModelError(string.Empty, "Incorrect password.");
                return View(model);
            }

            HttpContext.Session.SetInt32("UserId", reader.GetInt32("user_id"));
            HttpContext.Session.SetString("FullName", reader.GetString("full_name"));

            return RedirectToAction("Index", "Home");
        }

        // GET: register page
        [HttpGet]
        public IActionResult Register()
        {
            if (HttpContext.Session.GetInt32("UserId") != null)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        // POST: create a new account
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model, [FromServices] DbConnectionFactory connectionFactory)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string email = model.Email.Trim().ToLower();

            try
            {
                using var connection = connectionFactory.CreateConnection();
                await connection.OpenAsync();

                // Check that the email is not already used.
                using (var checkCommand = new MySqlCommand("SELECT COUNT(*) FROM users WHERE email = @email", connection))
                {
                    checkCommand.Parameters.AddWithValue("@email", email);
                    long count = Convert.ToInt64(await checkCommand.ExecuteScalarAsync());
                    if (count > 0)
                    {
                        ModelState.AddModelError("Email", "This email is already registered.");
                        return View(model);
                    }
                }

                string salt = PasswordHelper.CreateSalt();
                string hash = PasswordHelper.HashPassword(model.Password, salt);

                string query = @"INSERT INTO users (full_name, email, password_hash, password_salt)
                                 VALUES (@name, @email, @hash, @salt)";

                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@name", model.FullName.Trim());
                command.Parameters.AddWithValue("@email", email);
                command.Parameters.AddWithValue("@hash", hash);
                command.Parameters.AddWithValue("@salt", salt);

                await command.ExecuteNonQueryAsync();

                TempData["SuccessMessage"] = "Account created. You can now log in.";
                return RedirectToAction("Login");
            }
            catch (MySqlException ex)
            {
                ModelState.AddModelError(string.Empty, "Database error: " + ex.Message);
                return View(model);
            }
        }

        // Logout and clear the session.
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
