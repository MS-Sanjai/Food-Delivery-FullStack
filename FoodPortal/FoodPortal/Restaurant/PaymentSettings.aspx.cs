using FoodPortal.SqlHelper;
using Stripe;
using System;
using System.Data.SqlClient;
using System.Security.Principal;
using System.Web.UI;

namespace FoodPortal.Restaurant
{
    public partial class PaymentSettings : System.Web.UI.Page
    {
        // Replace with your real Secret Key from Stripe Dashboard
        private const string StripeSecretKey = "";

        public int CurrentRestaurantId => Session["RestaurantId"] != null ? Convert.ToInt32(Session["RestaurantId"]) : 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            StripeConfiguration.ApiKey = StripeSecretKey;

            if (CurrentRestaurantId == 0)
            {
                Response.Redirect("~/Login/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadCurrentStripeStatus();
            }
        }

        private void LoadCurrentStripeStatus()
        {
            string existingId = GetStripeIdFromDb(CurrentRestaurantId);
            if (!string.IsNullOrEmpty(existingId))
            {
                lblStripeId.Text = existingId;
                mvStripe.ActiveViewIndex = 1; // Show "Connected" view
            }
        }

        protected void btnConnect_Click(object sender, EventArgs e)
        {
            StripeConfiguration.ApiKey = StripeSecretKey;

            try
            {
                // 1. Create the account WITHOUT forcing capabilities
                var accountOptions = new AccountCreateOptions
                {
                    Type = "express",
                    Country = "AE", // Explicitly set to UAE
                    Capabilities = new AccountCapabilitiesOptions
                    {
                        // In the UAE, we typically request 'transfers' 
                        // Stripe handles the 'card_payments' part automatically for Express
                        Transfers = new AccountCapabilitiesTransfersOptions { Requested = true }
                    }
                };

                var accountService = new AccountService();
                Account account = accountService.Create(accountOptions);

                // 2. Save ID and Redirect (Existing logic)
                UpdateStripeIdInDb(CurrentRestaurantId, account.Id);

                var linkOptions = new AccountLinkCreateOptions
                {
                    Account = account.Id,
                    RefreshUrl = Request.Url.AbsoluteUri,
                    ReturnUrl = Request.Url.AbsoluteUri + "?status=success",
                    Type = "account_onboarding",
                };

                var linkService = new AccountLinkService();
                AccountLink link = linkService.Create(linkOptions);

                Response.Redirect(link.Url);
            }
            catch (StripeException ex)
            {
                // Log the error
                ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('Error: {ex.Message}');", true);
            }
        }

        protected void btnDashboard_Click(object sender, EventArgs e)
        {
            // 1. Initialize Stripe with your Secret Key
            StripeConfiguration.ApiKey = "";

            try
            {
                // 2. Get the ID from your database (e.g., acct_1PZ...)
                string stripeId = GetStripeIdFromDb(CurrentRestaurantId);

                if (string.IsNullOrEmpty(stripeId))
                {
                    // Give them a message if they haven't connected yet
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please connect your account first!');", true);
                    return;
                }

                // 3. This is the part that was failing
                var service = new LoginLinkService();
                LoginLink loginLink = service.Create(stripeId);

                // 4. THIS IS THE LINK! 
                // We push the user's browser directly to this URL
                Response.Redirect(loginLink.Url);
            }
            catch (StripeException ex)
            {
                // This error happens if the restaurant hasn't finished their onboarding
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Your account is not fully setup on Stripe yet. Please complete onboarding.');", true);
            }
        }

        // Helper Database Methods
        private string GetStripeIdFromDb(int rid)
        {
            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                string sql = "SELECT StripeAccountId FROM Restaurant WHERE RestaurantId = @rid";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@rid", rid);
                con.Open();
                object res = cmd.ExecuteScalar();
                return res != null ? res.ToString() : null;
            }
        }

        private void UpdateStripeIdInDb(int rid, string sid)
        {
            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                string sql = "UPDATE Restaurant SET StripeAccountId = @sid WHERE RestaurantId = @rid";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@sid", sid);
                cmd.Parameters.AddWithValue("@rid", rid);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}