using MySqlConnector;

namespace ExpenseTrackSystem.Data
{
    // This class creates MySQL connections using the connection string
    // stored in appsettings.json.
    public class DbConnectionFactory
    {
        private readonly IConfiguration _configuration;

        // IConfiguration is injected by ASP.NET Core so we can read appsettings.json.
        public DbConnectionFactory(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // Returns a new MySQL connection. The caller opens and closes it.
        public MySqlConnection CreateConnection()
        {
            string? connectionString = _configuration.GetConnectionString("DefaultConnection");
            return new MySqlConnection(connectionString);
        }
    }
}
