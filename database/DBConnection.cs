
using MySql.Data.MySqlClient;
using System.Data;
using System.Threading.Tasks;

namespace AutomatedPayrollSystem.Database
{
    public class DBConnection
    {
        private static readonly string connectionString =
            "Server=localhost;" +
            "Port=3306;" +
            "Database=automated_payroll_db;" +
            "Uid=root;" +
            "Pwd=;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        public static async Task<bool> TestConnectionAsync()
        {
            try
            {
                using (MySqlConnection connection = GetConnection())
                {
                    await connection.OpenAsync();

                    return connection.State == ConnectionState.Open;
                }
            }
            catch (MySqlException)
            {
                return false;
            }
        }
    }
}
