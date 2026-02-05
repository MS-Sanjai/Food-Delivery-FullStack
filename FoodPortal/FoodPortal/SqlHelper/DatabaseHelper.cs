using System.Configuration;
using System.Data.SqlClient;

namespace FoodPortal.SqlHelper
{
    public static  class DatabaseHelper
    {
        public static SqlConnection GetConnection()
        {
            string conStr = ConfigurationManager.ConnectionStrings["MyConn"].ConnectionString;
            return new SqlConnection(conStr);
        }
    }
}