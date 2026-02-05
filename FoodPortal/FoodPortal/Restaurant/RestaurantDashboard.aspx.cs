using System;

namespace FoodPortal.Restaurant
{
    public partial class RestaurantDashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // If session missing → force login
                if (Session["RestaurantUser"] == null)
                {
                    Response.Redirect("~/Login/Login.aspx");
                    return;
                }

                // Show username
                lblUsername.Text = Session["RestaurantUser"].ToString();
            }
        }
    }
}