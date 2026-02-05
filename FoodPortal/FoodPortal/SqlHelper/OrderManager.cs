using System.Data.SqlClient;

namespace FoodPortal.SqlHelper
{
    public class OrderManager
    {
        public static int UpdateOrderStatus(int orderId, string status)
        {
            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                string sql = "UPDATE Orders SET OrderStatus = @status WHERE OrderId = @id";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@id", orderId);
                    con.Open();
                    return cmd.ExecuteNonQuery(); // Returns number of rows affected
                }
            }
        }
    }
}