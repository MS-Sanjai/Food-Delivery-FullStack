using System.Data;
using Microsoft.Data.SqlClient;

namespace Customer_Portal_API.sqlHelper
{
    public interface ISqlConnectionFactory
    {
        SqlConnection GetSqlConnection();
    }
    public class DataBasehelper : ISqlConnectionFactory
    {
        private readonly string _connectionString;

        public DataBasehelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        public SqlConnection GetSqlConnection()
        {
            var connection = new SqlConnection(_connectionString);
            return connection;
        }
    }
}
