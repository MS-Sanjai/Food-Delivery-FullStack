using FoodPortal.helper;
using FoodPortal.SqlHelper;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FoodPortal.Restaurant
{
    public partial class RestaurantList : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCompanies();
                LoadRestaurants();
                LoadCountries();
                LoadCompanyDropdown();
            }
        }

        private void LoadRestaurants()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"
                                 SELECT r.RestaurantId, r.Name,r.RestaurantName, r.Mobile, r.Whatsapp,
                                  r.Location, r.Street,
                                 e.Name AS EmiratesName, c.Name AS CountryName
                                FROM Restaurant r
                                LEFT JOIN Emirates e ON r.EmiratesId = e.EmiratesId
                                LEFT JOIN Country c ON r.CountryId = c.CountryId
                                WHERE  r.CompanyId = @CompanyId
                                ORDER BY r.RestaurantId DESC ";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CompanyId", ddlCompany.SelectedValue);

                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvRestaurants.DataSource = dt;
                gvRestaurants.DataBind();
            }
        }

        protected void gvRestaurants_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditRestaurant")
            {
                string restaurantId = e.CommandArgument.ToString();

                // Example: redirect to edit page
                Response.Redirect("RestaurantEdit.aspx?id=" + restaurantId);
            }

            if (e.CommandName == "CreateLogin")
            {
                int restaurantId = Convert.ToInt32(e.CommandArgument);

                // Already created → do nothing
                if (isRestuarantUserExists(restaurantId))
                {
                    return;
                }

                // Fill modal
                string restaurantName = GetRestaurantName(restaurantId);
                txtLoginUsername.Text = restaurantName;
                hfRestaurantLoginId.Value = restaurantId.ToString();

                // Show modal
                ScriptManager.RegisterStartupScript(this, GetType(), "openLoginModal",
                   "var myModal = new bootstrap.Modal(document.getElementById('createLoginModal')); myModal.show();", true);
            }
        }

        private void LoadCompanies()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT CompanyId, Name FROM Company ORDER BY Name ASC";

                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlCompany.DataSource = dt;
                ddlCompany.DataTextField = "Name";
                ddlCompany.DataValueField = "CompanyId";
                ddlCompany.DataBind();

                ddlCompany.Items.Insert(0, new ListItem("-- Select Company --", "0"));
            }
        }

        private void LoadCompanyDropdown()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT CompanyId, Name FROM Company", conn);
                conn.Open();

                ddlCompanyModal.DataSource = cmd.ExecuteReader();
                ddlCompanyModal.DataTextField = "Name";
                ddlCompanyModal.DataValueField = "CompanyId";
                ddlCompanyModal.DataBind();
            }
            ddlCompanyModal.Items.Insert(0, new ListItem("-- Select Company --", "0"));
        }

        protected void ddlCompany_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadRestaurants();
        }

        protected void ddlCountry_SelectedIndexChanged(object sender, EventArgs e)
        {
            int countryId = int.Parse(ddlCountry.SelectedValue);
            LoadEmirates(countryId);

            // Reopen modal (Bootstrap 5)
            ScriptManager.RegisterStartupScript(this, GetType(), "ShowModal",
                "var myModal = new bootstrap.Modal(document.getElementById('addRestaurantModal')); myModal.show();",
                true);
        }


        private void LoadCountries()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT CountryId, Name FROM Country", conn);
                conn.Open();

                ddlCountry.DataSource = cmd.ExecuteReader();
                ddlCountry.DataTextField = "Name";
                ddlCountry.DataValueField = "CountryId";
                ddlCountry.DataBind();
            }

            ddlCountry.Items.Insert(0, new ListItem("-- Select Country --", "0"));
        }

        private void LoadEmirates(int countryId)
        {
            ddlEmirates.Items.Clear();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT EmiratesId, Name FROM Emirates WHERE CountryId=@CountryId", conn);
                cmd.Parameters.AddWithValue("@CountryId", countryId);

                conn.Open();

                ddlEmirates.DataSource = cmd.ExecuteReader();
                ddlEmirates.DataTextField = "Name";
                ddlEmirates.DataValueField = "EmiratesId";
                ddlEmirates.DataBind();
            }

            ddlEmirates.Items.Insert(0, new ListItem("-- Select Emirates --", "0"));
        }

        protected void btnSaveRestaurant_Click(object sender, EventArgs e)
        {
            if (!fuLogo.HasFile && !fuCoverPic.HasFile)
            {
                // At least one image recommended, but not mandatory
            }

            // Variables to hold file data
            string logoPath = null;
            string logoName = null;
            string logoContentType = null;
            string coverPath = null;
            string coverName = null;
            string coverContentType = null;

            // Process Logo
            if (fuLogo.HasFile)
            {
                if (!IsValidImage(fuLogo.PostedFile))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Logo: Only JPG, JPEG, PNG files allowed!');", true);
                    return;
                }

                string logoFolder = @"D:\imageStore\RestaurantLogo\";
                Directory.CreateDirectory(logoFolder);

                string logoFileName = Guid.NewGuid() + Path.GetExtension(fuLogo.FileName);
                fuLogo.SaveAs(Path.Combine(logoFolder, logoFileName));

                logoPath = "/RestaurantLogo/" + logoFileName;
                logoContentType = fuLogo.PostedFile.ContentType;
            }

            // Process Cover Pic
            if (fuCoverPic.HasFile)
            {
                if (!IsValidImage(fuCoverPic.PostedFile))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Cover: Only JPG, JPEG, PNG files allowed!');", true);
                    return;
                }
                string coverFolder = @"D:\imageStore\RestaurantCoverImages\";
                Directory.CreateDirectory(coverFolder);

                string coverFileName = Guid.NewGuid() + Path.GetExtension(fuCoverPic.FileName);
                fuCoverPic.SaveAs(Path.Combine(coverFolder, coverFileName));

                coverPath = "/RestaurantCoverImages/" + coverFileName;
                coverContentType = fuCoverPic.PostedFile.ContentType;
            }

            int companyId = int.Parse(ddlCompanyModal.SelectedValue);
            int countryId = int.Parse(ddlCountry.SelectedValue);
            int emiratesId = int.Parse(ddlEmirates.SelectedValue);
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"
                                INSERT INTO Restaurant
                                (CompanyId, Code, Name, RestaurantName, Mobile, Tel, WhatsApp, Location, Street, 
                                 EmiratesId, CountryId, Type, Status, FromDate, ToDate, Listing, Review, Menu, 
                                 GroupName, LogoPath, LogoContentType, CoverPicPath, CoverContentType,
                                 ItemType, SpecialOffer,
                                 CreatedOn)
                                VALUES
                                (@CompanyId, @Code, @Name, @RestaurantName, @Mobile, @Tel, @WhatsApp, @Location, @Street,
                                 @EmiratesId, @CountryId, @Type, 'Active', @FromDate, @ToDate, @Listing, @Review, @Menu,
                                 @GroupName, @LogoPath, @LogoContentType, @CoverPicPath, @CoverContentType,
                                 @ItemType, @SpecialOffer,GETDATE())";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@CompanyId", companyId);
                cmd.Parameters.AddWithValue("@Code", txtCode.Text.Trim());
                cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@RestaurantName", textResName.Text.Trim());
                cmd.Parameters.AddWithValue("@Mobile", txtMobile.Text.Trim());
                cmd.Parameters.AddWithValue("@Tel", txtTel.Text.Trim());
                cmd.Parameters.AddWithValue("@WhatsApp", txtWhatsApp.Text.Trim());
                cmd.Parameters.AddWithValue("@Location", txtLocation.Text.Trim());
                cmd.Parameters.AddWithValue("@Street", txtStreet.Text.Trim());
                cmd.Parameters.AddWithValue("@EmiratesId", emiratesId);
                cmd.Parameters.AddWithValue("@CountryId", countryId);
                cmd.Parameters.AddWithValue("@Type", ddlType.SelectedValue ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@FromDate", string.IsNullOrEmpty(txtFromDate.Text) ? (object)DBNull.Value : txtFromDate.Text);
                cmd.Parameters.AddWithValue("@ToDate", string.IsNullOrEmpty(txtToDate.Text) ? (object)DBNull.Value : txtToDate.Text);
                cmd.Parameters.AddWithValue("@Listing", txtListing.Text.Trim());
                cmd.Parameters.AddWithValue("@Review", ddlReview.SelectedValue ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Menu", ddlMenu.SelectedValue ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@GroupName", txtGroupName.Text.Trim());
                cmd.Parameters.AddWithValue("@ItemType",
    string.IsNullOrEmpty(ddlDefaultItemType.SelectedValue)
        ? (object)DBNull.Value
        : ddlDefaultItemType.SelectedValue);

                cmd.Parameters.AddWithValue("@SpecialOffer",
                    ddlDefaultSpecialOffer.SelectedValue);

                // Add image parameters (NULL if no file)
                cmd.Parameters.AddWithValue("@LogoPath",
     string.IsNullOrEmpty(logoPath) ? (object)DBNull.Value : logoPath);
                cmd.Parameters.Add("@LogoContentType", SqlDbType.NVarChar).Value = logoContentType != null ? (object)logoContentType : DBNull.Value;

                cmd.Parameters.AddWithValue("@CoverPicPath",
    string.IsNullOrEmpty(coverPath) ? (object)DBNull.Value : coverPath);
                cmd.Parameters.Add("@CoverContentType", SqlDbType.NVarChar).Value = coverContentType != null ? (object)coverContentType : DBNull.Value;

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            LoadRestaurants();
            clearModalFields();

            ScriptManager.RegisterStartupScript(this, GetType(), "s",
              "var m = new bootstrap.Modal(document.getElementById('addModal')); m.hide(); alert('Company added successfully!');",
              true);
        }

        private bool IsValidImage(HttpPostedFile file)
        {
            string ext = Path.GetExtension(file.FileName).ToLower();
            return ext == ".jpg" || ext == ".jpeg" || ext == ".png";
        }

        protected void btnSaveLogin_Click(object sender, EventArgs e)
        {
            string restaurantId = hfRestaurantLoginId.Value;
            string username = txtLoginUsername.Text;
            string password = txtLoginPassword.Text;
            string confirm = txtLoginConfirmPassword.Text;

            if (password != confirm)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "PwdError",
                    "alert('Passwords do not match');", true);
                return;
            }

            string hash = PasswordHelper.ComputeHash(password);

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(@"
            INSERT INTO RestaurantUser (RestaurantId, Username, PasswordHash, IsActive)
            VALUES (@RestaurantId, @Username, @PasswordHash, 1)", conn);

                cmd.Parameters.AddWithValue("@RestaurantId", restaurantId);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@PasswordHash", hash);

                conn.Open();
                cmd.ExecuteNonQuery();
                LoadRestaurants();
            }

            ScriptManager.RegisterStartupScript(this, GetType(), "HideLoginModal",
                "var m = bootstrap.Modal.getInstance(document.getElementById('createLoginModal')); m.hide();", true);
        }


        private bool isRestuarantUserExists(int restuarantId)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM RestaurantUser  WHERE RestaurantId =@RestaurantId AND IsActive=1 ";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@RestaurantId", restuarantId);
                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        protected void gvRestaurants_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                int restaurantId = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "RestaurantId"));

                // Find the Create Login button
                Button btnCreateLogin = (Button)e.Row.FindControl("btnCreateLogin");

                if (btnCreateLogin != null)
                {
                    // Check if login already created
                    if (isRestuarantUserExists(restaurantId))
                    {
                        btnCreateLogin.Enabled = false;
                        btnCreateLogin.Text = "Login Created";
                        btnCreateLogin.CssClass = "btn btn-secondary btn-sm";
                    }
                }
            }
        }

        private string GetRestaurantName(int restaurantId)
        {
            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                string query = "SELECT NAME FROM Restaurant WHERE RestaurantId=@RestaurantId ";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@RestaurantId", restaurantId);
                con.Open();

                return cmd.ExecuteScalar().ToString();
            }
        }

        private void clearModalFields()
        {
            ddlCompanyModal.SelectedIndex = 0;
            txtCode.Text = "";
            txtName.Text = "";
            textResName.Text = "";
            txtTel.Text = "";
            txtMobile.Text = "";
            txtWhatsApp.Text = "";
            txtLocation.Text = "";
            ddlEmirates.SelectedIndex = 0;
            ddlCountry.SelectedIndex = 0;
            ddlType.SelectedIndex = 0;
            txtStreet.Text = "";
            txtFromDate.Text = "";
            txtToDate.Text = "";
            txtListing.Text = "";
            ddlReview.SelectedIndex = 0;
            ddlMenu.SelectedIndex = 0;
            txtGroupName.Text = "";
            ddlDefaultItemType.SelectedIndex = 0;
            ddlDefaultSpecialOffer.SelectedValue = "No Offer";

            ScriptManager.RegisterStartupScript(
                                           this,
                                           GetType(),
                                           "clearFileUploads",
                                           "clearFileUploads();",
                                           true
                                       );

        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            clearModalFields();
        }
    }
}