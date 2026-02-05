using Customer_Portal_API.Model.Request;
using Customer_Portal_API.Model.Response;
using Customer_Portal_API.sqlHelper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Web.Http;
using FromBodyAttribute = Microsoft.AspNetCore.Mvc.FromBodyAttribute;
using HttpPostAttribute = Microsoft.AspNetCore.Mvc.HttpPostAttribute;
using LoginRequest = Customer_Portal_API.Model.Request.LoginRequest;
using RouteAttribute = Microsoft.AspNetCore.Mvc.RouteAttribute;


namespace Customer_Portal_API.Controllers
{
    [ApiController]                               
    [Route("api/customer")]                         
    public class LoginController : ControllerBase   
    {
        private readonly ISqlConnectionFactory _dbFactory;

        public LoginController(ISqlConnectionFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        [HttpPost("login")]                            
        public IActionResult CustomerLogin([FromBody] LoginRequest request)
        {
            string hashedPassword = PasswordHelper.ComputeHash(request.PasswordHash);
            using var conn = _dbFactory.GetSqlConnection();
            conn.Open();

            string query = @"SELECT CustomerId, FullName FROM Customers
                             WHERE Email = @Email AND PasswordHash = @PasswordHash";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Email", request.Email ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@PasswordHash",hashedPassword);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return Ok(new LoginResponse
                {
                    Success = true,
                    CustomerId = reader.GetInt32("CustomerId"),
                    FullName = reader.GetString("FullName"),
                    Message = "Login Successfully"
                });
            }

            return Ok(new LoginResponse
            {
                Success = false,
                Message = "Invalid email or password."
            });
        }

        [HttpPost("register")]
        public IActionResult RegisterCustomer([FromBody] RegisterLoginRequest request)
        {
            string hashedPassword = PasswordHelper.ComputeHash(request.PasswordHash);
            if (request == null) return BadRequest("Invalid client request");

            using var conn = _dbFactory.GetSqlConnection();
            conn.Open();

            // SQL Query to insert and return the new ID
            string query = @"INSERT INTO Customers (FullName, Email, Phone, PasswordHash, IsActive) 
                     VALUES (@FullName, @Email, @Phone, @PasswordHash, 1);
                     SELECT SCOPE_IDENTITY();";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@FullName", request.FullName ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Email", request.Email ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Phone", request.Phone ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);

            try
            {
                var newId = cmd.ExecuteScalar();

                return Ok(new
                {
                    Success = true,
                    Message = "Customer registered successfully",
                    CustomerId = Convert.ToInt32(newId)
                });
            }
            catch (SqlException ex)
            {
                // Handle duplicate email errors or database issues
                return BadRequest(new { Success = false, Message = "Registration failed: " + ex.Message });
            }
        }
    }
}
