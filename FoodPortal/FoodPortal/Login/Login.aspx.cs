using FoodPortal.helper;
using FoodPortal.SqlHelper;
using System;
using System.Data.SqlClient;

namespace FoodPortal.Login
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                lblMessage.CssClass = "alert alert-danger d-none";
            }
        }

       protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if(string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) )
            {
                showError("Please enter both username and password.");
                return;
            }
            else if (username.Equals("ADMIN",StringComparison.OrdinalIgnoreCase))
            {
                bool checkuserNameAndPassword=validateAdminUser(username,password);
                   if(checkuserNameAndPassword)
                {
                    Session["AdminLoggedIn"] = true;
                    Session["AdminUser"] = username;
                    Response.Redirect("~/Admin/AdminDashboard.aspx");
                }
                else
                {
                    showError("Invalid username or password. Please try again.");
                }
            }
            else
            {
                int restaurantId= validateRestaurantUser(username,password);
                if(restaurantId > 0)
                {
                    Session["RestaurantLoggedIn"] = true;
                    Session["RestaurantId"] = restaurantId;
                    Session["RestaurantUser"] = username;
                    Response.Redirect("~/Restaurant/RestaurantDashboard.aspx");
                }
            }
        }


        private bool validateAdminUser(string username,string password)
        {
           
            using(SqlConnection conn=DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT PasswordHash FROM AdminUser WHERE FullName = @FullName";             
                    SqlCommand cmd = new SqlCommand(query,conn);
                    cmd.Parameters.AddWithValue("@FullName", username);
                    object result=cmd.ExecuteScalar();
                    if (result == null || result == DBNull.Value)
                    {
                        showError("Login failed: Invalid username.");
                        return false;
                    }
                    string storedHash = result.ToString();
                  
                    bool isPasswordCorrect = PasswordHelper.VerifyPassword(password, storedHash);

                    if (!isPasswordCorrect)
                    {
                        showError("Login failed: Incorrect password.");
                        return false;
                    }
                    return true;
                
            }
        }
        private int validateRestaurantUser(string username,string password)
        {
            using(SqlConnection con=DatabaseHelper.GetConnection())
            {
                con.Open();
                string query = "SELECT RestaurantId,PasswordHash FROM RestaurantUser WHERE  Username=@Username AND IsActive=1 ";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", username);
               using(SqlDataReader reader = cmd.ExecuteReader())
                {
                    if(!reader.HasRows)
                    {
                        showError("Login failed:Invalid user");
                        return -1;
                    }
                    reader.Read();
                    int restaurantId = reader.GetInt32(reader.GetOrdinal("RestaurantId"));
                    string storedhash=reader.GetString(reader.GetOrdinal("PasswordHash"));
                    bool isPasswordCorrect=PasswordHelper.VerifyPassword(password,storedhash);
                    if (!isPasswordCorrect)
                    {
                        showError("Login failed:Password is incorrect");
                        return -1;
                    }
                    return restaurantId;

                }
               
            }
        }
        private void showError(string message)
        {
            lblMessage.Text = $"<i class='bi bi-exclamation-triangle'></i> {message}";
            lblMessage.CssClass = "alert alert-danger";
        }
    }
}