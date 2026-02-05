using FoodPortal.SqlHelper;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace FoodPortal.Company
{
    public partial class CompanyList : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCompanies();
            }
        }

        private void LoadCompanies()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT CompanyId, Name, ContactPerson, MobileNumber, WhatsAppNumber, Email, Location FROM Company ORDER BY Name";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvCompanies.DataSource = dt;
                gvCompanies.DataBind();
            }
        }

        // ADD NEW COMPANY
        protected void btnAddSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string name = txtAddName.Text.Trim();
            string contact = txtAddContact.Text.Trim();
            string mobile = txtAddMobile.Text.Trim();
            string whatsapp = txtAddWhatsApp.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(contact) || string.IsNullOrEmpty(mobile))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "a", "alert('Please fill all required fields!');", true);
                return;
            }

            byte[] logo = null;
            string fileName = null;
            string contentType = null;
            if (fuAddLogo.HasFile)
            {
                logo = fuAddLogo.FileBytes;
                fileName = fuAddLogo.FileName;
                contentType = fuAddLogo.PostedFile.ContentType;
            }

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string q = @"INSERT INTO Company (Name, ContactPerson, MobileNumber, WhatsAppNumber, Email, Location, Logo, LogoFileName, LogoContentType, CreatedDate)
                             VALUES (@Name, @Contact, @Mobile, @WhatsApp, @Email, @Location, @Logo, @FileName, @ContentType, GETDATE())";

                using (SqlCommand cmd = new SqlCommand(q, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Contact", contact);
                    cmd.Parameters.AddWithValue("@Mobile", mobile);
                    cmd.Parameters.AddWithValue("@WhatsApp", string.IsNullOrEmpty(whatsapp) ? (object)DBNull.Value : whatsapp);
                    cmd.Parameters.AddWithValue("@Email", (object)txtAddEmail.Text.Trim() ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Location", (object)txtAddLocation.Text.Trim() ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Logo", logo ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@FileName", fileName ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@ContentType", contentType ?? (object)DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }

            LoadCompanies();
            ScriptManager.RegisterStartupScript(this, GetType(), "s",
                "var m = new bootstrap.Modal(document.getElementById('addModal')); m.hide(); alert('Company added successfully!');",
                true);
        }

        protected void gvCompanies_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditCompany")
            {
                int companyId = Convert.ToInt32(e.CommandArgument);
                LoadCompanyForEdit(companyId);
            }
        }

        private void LoadCompanyForEdit(int companyId)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string q = "SELECT Name, ContactPerson, MobileNumber, WhatsAppNumber, Email, Location FROM Company WHERE CompanyId = @Id";
                using (SqlCommand cmd = new SqlCommand(q, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", companyId);
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            hdnEditCompanyId.Value = companyId.ToString();
                            txtEditName.Text = dr["Name"].ToString();
                            txtEditContact.Text = dr["ContactPerson"].ToString();
                            txtEditMobile.Text = dr["MobileNumber"].ToString();
                            txtEditWhatsApp.Text = dr["WhatsAppNumber"] is DBNull ? "" : dr["WhatsAppNumber"].ToString();
                            txtEditEmail.Text = dr["Email"] is DBNull ? "" : dr["Email"].ToString();
                            txtEditLocation.Text = dr["Location"] is DBNull ? "" : dr["Location"].ToString();

                            string mobile = dr["MobileNumber"].ToString();
                            string whatsapp = dr["WhatsAppNumber"] is DBNull ? "" : dr["WhatsAppNumber"].ToString();
                            bool same = mobile == whatsapp && !string.IsNullOrEmpty(mobile);

                            ScriptManager.RegisterStartupScript(this, GetType(), "showEdit",
                                $"var m = new bootstrap.Modal(document.getElementById('editModal')); m.show(); " +
                                $"document.getElementById('chkSameAsMobileEdit').checked = {same.ToString().ToLower()}; " +
                                $"document.getElementById('{txtEditWhatsApp.ClientID}').readOnly = {same.ToString().ToLower()};",
                                true);
                        }
                    }
                }
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            if (!int.TryParse(hdnEditCompanyId.Value, out int id) || id <= 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "err", "alert('Invalid company selected!');", true);
                return;
            }

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string q = @"UPDATE Company SET
                             Name = @Name, ContactPerson = @Contact, MobileNumber = @Mobile,
                             WhatsAppNumber = @WhatsApp, Email = @Email, Location = @Location
                             WHERE CompanyId = @Id";

                using (SqlCommand cmd = new SqlCommand(q, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.Parameters.AddWithValue("@Name", txtEditName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Contact", txtEditContact.Text.Trim());
                    cmd.Parameters.AddWithValue("@Mobile", txtEditMobile.Text.Trim());
                    cmd.Parameters.AddWithValue("@WhatsApp", (object)txtEditWhatsApp.Text.Trim() ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Email", (object)txtEditEmail.Text.Trim() ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Location", (object)txtEditLocation.Text.Trim() ?? DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }

            LoadCompanies();
            ScriptManager.RegisterStartupScript(this, GetType(), "success",
                "alert('Company updated successfully!'); var m = new bootstrap.Modal(document.getElementById('editModal')); m.hide();",
                true);
        }
    }
}