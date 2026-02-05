using System;
using System.Data;
using System.Data.SqlClient;
using FoodPortal.SqlHelper;

namespace FoodPortal.Restaurant
{
    public partial class ManageDeliveryStaff : System.Web.UI.Page
    {
        // Get RestaurantId from Session established at Login
        public int CurrentRestaurantId => Session["RestaurantId"] != null ? Convert.ToInt32(Session["RestaurantId"]) : 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (CurrentRestaurantId == 0)
            {
                Response.Redirect("~/Login/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadStaff();
            }
        }

        private void LoadStaff()
        {
            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                string sql = "SELECT FullName, Phone, IsActive FROM DeliveryPersons WHERE RestaurantId = @rid";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@rid", CurrentRestaurantId);

                con.Open();
                gvDeliveryStaff.DataSource = cmd.ExecuteReader();
                gvDeliveryStaff.DataBind();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtPhone.Text))
                return;

            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                string sql = "INSERT INTO DeliveryPersons (RestaurantId, FullName, Phone, IsActive) VALUES (@rid, @name, @phone, 1)";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@rid", CurrentRestaurantId);
                cmd.Parameters.AddWithValue("@name", txtFullName.Text.Trim());
                cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());

                con.Open();
                cmd.ExecuteNonQuery();
            }

            // Clear UI and Refresh List
            txtFullName.Text = "";
            txtPhone.Text = "";
            LoadStaff();
        }
    }
}