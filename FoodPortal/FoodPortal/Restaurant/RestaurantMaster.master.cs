using System;

namespace FoodPortal.Restaurant
{
    public partial class RestaurantMaster : System.Web.UI.MasterPage
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["RestaurantLoggedIn"] == null || !(bool)Session["RestaurantLoggedIn"])
            {
                Response.Redirect("~/Login/Login.aspx");
            }
        }
        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Login/Login.aspx");
        }
    }
}