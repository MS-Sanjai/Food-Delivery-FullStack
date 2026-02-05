using FoodPortal.SqlHelper;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FoodPortal.Restaurant
{
    public partial class RestaurantMenu : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CheckLogin();
                BindMainCategories();
                BindMenuItems();
            }
        }

        private void CheckLogin()
        {
            if (Session["RestaurantId"] == null)
                Response.Redirect("~/RestaurantLogin.aspx");
        }

        private int GetRestaurantId()
        {
            return Convert.ToInt32(Session["RestaurantId"]);
        }

        #region Bind Methods
        private void BindMainCategories()
        {
            using (SqlConnection con = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT CategoryId, CategoryName FROM TBL_MenuCategories WHERE RestaurantId=@rid AND IsActive=1", con))
            {
                cmd.Parameters.AddWithValue("@rid", GetRestaurantId());
                con.Open();
                ddlMainCategory.DataSource = cmd.ExecuteReader();
                ddlMainCategory.DataTextField = "CategoryName";
                ddlMainCategory.DataValueField = "CategoryId";
                ddlMainCategory.DataBind();
            }
            ddlMainCategory.Items.Insert(0, new ListItem("-- Select Category --", ""));
        }

        private void BindMenuItems()
        {
            string sql = @"
                            SELECT
                                mi.MenuItemId,
                                mi.ItemCode,
                                mi.ItemName,
                                mi.ItemType,
                                mi.ItemNameArabic,
                                mi.PriceSmall,
                                mi.PriceMedium,
                                mi.PriceLarge,
                                mi.Quantity,
                                mi.Status,
                                mi.SubCategory,
                                mi.ImagePath,       -- <-- include this
                                ISNULL(c.CategoryName, 'No Category') AS MainCategoryName
                            FROM TBL_MenuItems mi
                            LEFT JOIN TBL_MenuCategories c
                                ON mi.MainCategoryId = c.CategoryId
                            WHERE mi.RestaurantId = @rid
                            ORDER BY mi.MenuItemId DESC";


            using (SqlConnection con = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@rid", GetRestaurantId());
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvMenuItems.DataSource = dt;
                gvMenuItems.DataBind();
            }
        }
        #endregion

        #region Save Menu Item (INSERT / UPDATE)
        protected void btnSave_Click(object sender, EventArgs e)
        {
            string imagePath = null;
            string imageFileName = null;
            string imageContentType = null;

            if (fuImage.HasFile)
            {
                string ext = Path.GetExtension(fuImage.FileName).ToLower();
                if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(),
                        "imgErr", "alert('Only JPG, JPEG, PNG allowed');", true);
                    return;
                }

                imageFileName = Path.GetFileName(fuImage.FileName);
                imageContentType = fuImage.PostedFile.ContentType;

                // Create unique filename
                string uniqueFileName = $"{DateTime.Now:yyyyMMdd-HHmmss}_{Guid.NewGuid().ToString("N").Substring(0, 8)}{ext}";

                // You can change this folder as you prefer
                string folderPath = @"D:\\imageStore\\MenuImages\\";
                Directory.CreateDirectory(folderPath);

                string physicalPath = Path.Combine(folderPath, uniqueFileName);
                fuImage.SaveAs(physicalPath);

                // Relative path that will be used in browser / img src
                imagePath = "/MenuImages/" + uniqueFileName;
            }

            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();
                SqlCommand cmd;

                if (string.IsNullOrEmpty(hfMenuItemId.Value)) // INSERT
                {
                    cmd = new SqlCommand(@"
                INSERT INTO TBL_MenuItems
                (RestaurantId, MainCategoryId, SubCategory, ItemCode, ItemName, ItemNameArabic,
                 Description,
                 ImagePath, ImageFileName, ImageContentType,
                 PriceSmall, PriceMedium, PriceLarge, Status, Quantity,ItemType)
                VALUES
                (@RestaurantId, @MainCategoryId, @SubCategory, @ItemCode, @ItemName, @ItemNameArabic,
                 @Description,
                 @ImagePath, @ImageFileName, @ImageContentType,
                 @PriceSmall, @PriceMedium, @PriceLarge, @Status, @Quantity,@ItemType)", con);
                }
                else // UPDATE
                {
                    string sql = @"
                UPDATE TBL_MenuItems SET
                    MainCategoryId  = @MainCategoryId,
                    SubCategory     = @SubCategory,
                    ItemCode        = @ItemCode,
                    ItemName        = @ItemName,
                    ItemNameArabic  = @ItemNameArabic,
                    Description     = @Description,
                    PriceSmall      = @PriceSmall,
                    PriceMedium     = @PriceMedium,
                    PriceLarge      = @PriceLarge,
                    Status          = @Status,
                    Quantity        = @Quantity,
                    ItemType        =@ItemType";

                    // Only update image fields if new file was uploaded
                    if (fuImage.HasFile)
                    {
                        sql += @",
                    ImagePath       = @ImagePath,
                    ImageFileName   = @ImageFileName,
                    ImageContentType= @ImageContentType";
                    }

                    sql += " WHERE MenuItemId = @MenuItemId";

                    cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@MenuItemId", hfMenuItemId.Value);
                }

                cmd.Parameters.AddWithValue("@RestaurantId", GetRestaurantId());
                cmd.Parameters.AddWithValue("@MainCategoryId",
                    string.IsNullOrEmpty(ddlMainCategory.SelectedValue)
                        ? (object)DBNull.Value
                        : ddlMainCategory.SelectedValue);

                cmd.Parameters.AddWithValue("@SubCategory", txtSubCategory.Text.Trim());
                cmd.Parameters.AddWithValue("@ItemCode", txtItemCode.Text.Trim());
                cmd.Parameters.AddWithValue("@ItemName", txtItemName.Text.Trim());
                cmd.Parameters.AddWithValue("@ItemNameArabic", txtItemNameArabic.Text.Trim());
                cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());

                cmd.Parameters.AddWithValue("@PriceSmall", decimal.TryParse(txtPriceSmall.Text, out decimal ps) ? ps : 0);
                cmd.Parameters.AddWithValue("@PriceMedium", decimal.TryParse(txtPriceMedium.Text, out decimal pm) ? pm : 0);
                cmd.Parameters.AddWithValue("@PriceLarge", decimal.TryParse(txtPriceLarge.Text, out decimal pl) ? pl : 0);

                cmd.Parameters.AddWithValue("@Status", ddlStatus.SelectedValue);
                cmd.Parameters.AddWithValue("@Quantity", int.TryParse(txtQuantity.Text, out int q) ? q : 0);

                // Image parameters (only meaningful when new file uploaded)
                cmd.Parameters.AddWithValue("@ImagePath",
                    imagePath != null ? (object)imagePath : DBNull.Value);
                cmd.Parameters.AddWithValue("@ImageFileName",
                    imageFileName != null ? (object)imageFileName : DBNull.Value);
                cmd.Parameters.AddWithValue("@ImageContentType",
                    imageContentType != null ? (object)imageContentType : DBNull.Value);
                cmd.Parameters.AddWithValue("@ItemType",
                            string.IsNullOrEmpty(ddlDefaultItemType.SelectedValue)
                            ? (object)DBNull.Value
                            : ddlDefaultItemType.SelectedValue);

                cmd.ExecuteNonQuery();
            }

            ClearFields();
            BindMenuItems();
            ScriptManager.RegisterStartupScript(this, GetType(),
                "hide", "$('#menuModal').modal('hide');", true);
        }
        #endregion

        #region Edit / Delete
        protected void gvMenuItems_RowEditing(object sender, GridViewEditEventArgs e)
        {
            string id = gvMenuItems.DataKeys[e.NewEditIndex].Value.ToString();

            using (SqlConnection con = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT * FROM TBL_MenuItems WHERE MenuItemId=@id", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                SqlDataReader r = cmd.ExecuteReader();
                if (r.Read())
                {
                    hfMenuItemId.Value = id;
                    ddlMainCategory.SelectedValue = r["MainCategoryId"] == DBNull.Value ? "" : r["MainCategoryId"].ToString();
                    txtSubCategory.Text = r["SubCategory"].ToString();
                    txtItemCode.Text = r["ItemCode"].ToString();
                    txtItemName.Text = r["ItemName"].ToString();
                    txtItemNameArabic.Text = r["ItemNameArabic"].ToString();
                    txtDescription.Text = r["Description"].ToString();
                    txtPriceSmall.Text = r["PriceSmall"].ToString();
                    txtPriceMedium.Text = r["PriceMedium"].ToString();
                    txtPriceLarge.Text = r["PriceLarge"].ToString();
                    txtQuantity.Text = r["Quantity"].ToString();
                    ddlStatus.SelectedValue = r["Status"].ToString();
                }
            }

            ScriptManager.RegisterStartupScript(this, GetType(),
                "show", "$('#menuModal').modal('show');", true);
        }

        protected void btnSaveCategory_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "catErr", "alert('Category name is required');", true);
                return;
            }

            string imagePath = null;
            string imageFileName = null;
            string imageContentType = null;

            // 1. Handle Image Upload Logic
            if (fuCategoryImage.HasFile)
            {
                string ext = Path.GetExtension(fuCategoryImage.FileName).ToLower();
                if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "imgErr", "alert('Only JPG, JPEG, PNG allowed');", true);
                    return;
                }

                imageFileName = Path.GetFileName(fuCategoryImage.FileName);
                imageContentType = fuCategoryImage.PostedFile.ContentType;
                string uniqueFileName = $"{DateTime.Now:yyyyMMdd-HHmmss}_{Guid.NewGuid().ToString("N").Substring(0, 8)}{ext}";
                string folderPath = @"D:\imageStore\CategoryImages\";
                Directory.CreateDirectory(folderPath);
                string physicalPath = Path.Combine(folderPath, uniqueFileName);
                fuCategoryImage.SaveAs(physicalPath);
                imagePath = "/CategoryImages/" + uniqueFileName;
            }

            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction(); // Use transaction for data integrity

                try
                {
                    int categoryId;
                    string sql;

                    // 2. Insert or Update Category
                    if (string.IsNullOrEmpty(hfCategoryId.Value))
                    {
                        sql = @"INSERT INTO TBL_MenuCategories (RestaurantId, CategoryName, IsActive, ImageFileName, ImageContentType, ImagePath) 
                        OUTPUT INSERTED.CategoryId
                        VALUES (@RestaurantId, @CategoryName, 1, @ImageFileName, @ImageContentType, @ImagePath)";
                    }
                    else
                    {
                        sql = @"UPDATE TBL_MenuCategories SET CategoryName = @CategoryName" +
                              (fuCategoryImage.HasFile ? ", ImageFileName=@ImageFileName, ImageContentType=@ImageContentType, ImagePath=@ImagePath" : "") +
                              " WHERE CategoryId = @CategoryId AND RestaurantId = @RestaurantId";
                        categoryId = int.Parse(hfCategoryId.Value);
                    }

                    using (SqlCommand cmd = new SqlCommand(sql, con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@RestaurantId", GetRestaurantId());
                        cmd.Parameters.AddWithValue("@CategoryName", txtCategoryName.Text.Trim());
                        cmd.Parameters.AddWithValue("@ImageFileName", (object)imageFileName ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@ImageContentType", (object)imageContentType ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@ImagePath", (object)imagePath ?? DBNull.Value);

                        if (!string.IsNullOrEmpty(hfCategoryId.Value))
                        {
                            cmd.Parameters.AddWithValue("@CategoryId", hfCategoryId.Value);
                            cmd.ExecuteNonQuery();
                            categoryId = int.Parse(hfCategoryId.Value);
                        }
                        else
                        {
                            categoryId = (int)cmd.ExecuteScalar(); // Get the new ID for notes
                        }
                    }

                    // 3. Handle Kitchen Notes (The "Sub-Category" Logic)
                    // Assuming you added txtDefaultNotes to your ASPX
                    string rawNotes = hfNotesJson.Value;

                    // Delete old notes first (Standard practice for updates)
                    using (SqlCommand delCmd = new SqlCommand("DELETE FROM TBL_CategoryDefaultNotes WHERE CategoryId = @CategoryId", con, transaction))
                    {
                        delCmd.Parameters.AddWithValue("@CategoryId", categoryId);
                        delCmd.ExecuteNonQuery();
                    }

                    // Insert new notes if they exist
                    if (!string.IsNullOrEmpty(rawNotes))
                    {
                        string[] notesArray = rawNotes.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        foreach (string note in notesArray)
                        {
                            using (SqlCommand insNote = new SqlCommand(
                                "INSERT INTO TBL_CategoryDefaultNotes (CategoryId, NoteText) VALUES (@CategoryId, @NoteText)", con, transaction))
                            {
                                insNote.Parameters.AddWithValue("@CategoryId", categoryId);
                                insNote.Parameters.AddWithValue("@NoteText", note.Trim());
                                insNote.ExecuteNonQuery();
                            }
                        }
                    }

                    transaction.Commit(); // Save everything
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    ScriptManager.RegisterStartupScript(this, GetType(), "err", $"alert('Error: {ex.Message}');", true);
                    return;
                }
            }

            // 4. UI Cleanup
            txtCategoryName.Text = "";
            hfCategoryId.Value = "";
            BindMainCategories();
            BindMenuItems();

            ScriptManager.RegisterStartupScript(this, GetType(), "hideCategoryModal", "$('#categoryModal').modal('hide');", true);
        }

        protected void gvMenuItems_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(gvMenuItems.DataKeys[e.RowIndex].Value);

            using (SqlConnection con = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "DELETE FROM TBL_MenuItems WHERE MenuItemId=@id", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            BindMenuItems();
        }
        #endregion

        private void ClearFields()
        {
            hfMenuItemId.Value = "";
            ddlMainCategory.SelectedIndex = 0;
            txtSubCategory.Text = "";
            txtItemCode.Text = "";
            txtItemName.Text = "";
            txtItemNameArabic.Text = "";
            txtDescription.Text = "";
            txtPriceSmall.Text = "";
            txtPriceMedium.Text = "";
            txtPriceLarge.Text = "";
            txtQuantity.Text = "";
            ddlStatus.SelectedIndex = 0;
            ddlDefaultItemType.SelectedIndex = 0;
        }
    }
}