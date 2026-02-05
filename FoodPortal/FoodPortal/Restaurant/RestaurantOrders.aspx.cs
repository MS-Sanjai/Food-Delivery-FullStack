using FoodPortal.helper;
using FoodPortal.SignalR;
using FoodPortal.SqlHelper;
using Microsoft.AspNet.SignalR;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FoodPortal.Restaurant
{
    public partial class RestaurantOrders : System.Web.UI.Page
    {
        public int RestaurantId => Convert.ToInt32(Session["RestaurantId"]);

        protected void Page_Load(object sender, EventArgs e)
        {
            //if (Request.HttpMethod == "POST" && Request.Form["action"] == "getItems")
            //{
            //    int orderId = int.Parse(Request.Form["orderId"]);

            //    // return JSON and stop page rendering
            //    Response.Clear();
            //    Response.ContentType = "application/json";
            //    Response.Write(GetOrderItemsJson(orderId));
            //    Response.End(); // important to stop the rest of the page
            //}

            if (!IsPostBack)
            {
                LoadAllOrders();
            }
        }

        private void LoadAllOrders()
        {
            LoadGrid(gvPending, "Pending");
            LoadGrid(gvAccepted, "Accepted");
            LoadGrid(gvPreparing, "Preparing"); 
            LoadGrid(gvReady, "Ready");
            LoadGrid(gvPickedUp, "Pickedup");   
            LoadGrid(gvCompleted, "Completed");
            LoadGrid(gvCancelled, "Cancelled");
        }
        public string RenderCollapseRow(object orderId)
        {
            return $@"
                    <tr>
                        <td colspan='5' class='p-0 border-0'>
                            <div id='items_{orderId}' class='collapse'>
                                <div class='collapse-card p-4'>
                                    <h6 class='mb-3 text-primary'><i class='fa fa-list'></i> Order Items</h6>
                                    <div class='item-container'>
                                        <p class='text-muted'>Loading items...</p>
                                    </div>
                                </div>
                            </div>
                        </td>
                    </tr>";
        }
        private void LoadGrid(GridView gv, string status)
        {
            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                string sql = @"SELECT    
                                OrderId,
                                cus.FullName AS CustomerName,
                                cus.Phone AS Mobile,
                                adds.AddressLine1 AS Street,
                                adds.AddressLine2 AS Area,
                                adds.AddressLine3 AS City,
                                emi.name AS Emirates,
                                conn.name AS CountryName,
                                TotalAmount 
                                FROM Orders 
                                LEFT JOIN Customers cus ON Orders.CustomerId=cus.CustomerId
                                LEFT JOIN Address adds ON Orders.AddressId=adds.AddressId
                                LEFT JOIN Emirates emi ON adds.EmiratesId=emi.EmiratesId
                                LEFT JOIN Country conn ON adds.CountryId=conn.CountryId
                                WHERE RestaurantId = @rid 
                                AND OrderStatus = @status";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@rid", RestaurantId);
                    cmd.Parameters.AddWithValue("@status", status);
                    con.Open();
                    gv.DataSource = cmd.ExecuteReader();
                    gv.DataBind();
                }
            }
        }


        private void LoadItemsIfDataRow(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                int orderId = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "OrderId"));
                var gvItems = (GridView)e.Row.FindControl("gvItems");
                LoadOrderItems(orderId, gvItems);
            }
        }

        private void LoadOrderItems(int orderId, GridView gv)
        {
            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                string sql = "SELECT ItemName, Quantity, Price, (Quantity * Price) AS Total FROM OrderItems WHERE OrderId = @id";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", orderId);
                    con.Open();
                    gv.DataSource = cmd.ExecuteReader();
                    gv.DataBind();
                }
            }
        }

        protected async void GridView_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandArgument == null || string.IsNullOrEmpty(e.CommandName)) return;
            int orderId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "AssignAndDispatch")
            {
                // Find the dropdown in the specific row
                GridViewRow row = (GridViewRow)((Control)e.CommandSource).NamingContainer;
                DropDownList ddl = (DropDownList)row.FindControl("ddlDeliveryStaff");
                int deliveryPersonId = Convert.ToInt32(ddl.SelectedValue);

                if (deliveryPersonId > 0)
                {
                    // Fetch driver details to send live
                    string driverName = "";
                    string driverPhone = "";

                    using (SqlConnection con = DatabaseHelper.GetConnection())
                    {
                        string sql = "SELECT FullName, Phone FROM DeliveryPersons WHERE DeliveryPersonId = @id";
                        SqlCommand cmd = new SqlCommand(sql, con);
                        cmd.Parameters.AddWithValue("@id", deliveryPersonId);
                        con.Open();
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                driverName = r["FullName"].ToString();
                                driverPhone = r["Phone"].ToString();
                            }
                        }
                    }

                    AssignDriverToOrder(orderId, deliveryPersonId);
                    LoadAllOrders();

                    // Send EVERYTHING to SignalR
                    NotifyCustomer(orderId, "Pickedup", driverName, driverPhone);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please select a delivery person first!');", true);
                }
                return;
            }

            // Existing commands (Accept, Reject, etc.)
            string newStatus = "";
            switch (e.CommandName)
            {
                case "Accept":
                    newStatus = "Accepted";
                    UpdateOrderStatusWithTime(orderId, newStatus, "ConfirmedAt");
                    break;
                case "StartPreparing":
                    newStatus = "Preparing";
                    UpdateOrderStatusWithTime(orderId, newStatus, null); // No specific column needed usually
                    break;
                case "MarkReady":
                    newStatus = "Ready";
                    UpdateOrderStatusWithTime(orderId, newStatus, "ReadyAt");
                    break;
                case "MarkPickedUp":
                    newStatus = "Pickedup";
                    UpdateOrderStatusWithTime(orderId, newStatus, "PickedUpAt");
                    break;
                case "Complete":
                    newStatus = "Completed";
                    UpdateOrderStatusWithTime(orderId, newStatus, "DeliveredAt");
                    break;
                case "Reject":
                    newStatus = "Cancelled";
                    UpdateOrderStatusWithTime(orderId, newStatus, null);
                    break;
            }

            // Update status and refresh
            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                string sql = "UPDATE Orders SET OrderStatus = @status WHERE OrderId = @id AND RestaurantId = @rid";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@status", newStatus);
                    cmd.Parameters.AddWithValue("@id", orderId);
                    cmd.Parameters.AddWithValue("@rid", RestaurantId);
                    con.Open();
                    cmd.ExecuteNonQuery();

                }
            }
            int rowsAffected = UpdateOrderWithSecurity(orderId, newStatus);
            if (rowsAffected > 0)
            {
                // 3. Refresh UI
                LoadAllOrders();

                // 4. Notify via SignalR
                NotifyCustomer(orderId, newStatus);

                // Optional: Success message
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", $"console.log('Order {orderId} moved to {newStatus}');", true);
            }

        }
        private void AssignDriverToOrder(int orderId, int deliveryPersonId)
        {
            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                // Update both the status and the assigned delivery person ID
                string sql = @"UPDATE Orders 
                       SET OrderStatus = 'Pickedup', 
                           DeliveryPersonId = @dpId, 
                           PickedUpAt = GETDATE() 
                       WHERE OrderId = @id AND RestaurantId = @rid";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@dpId", deliveryPersonId);
                    cmd.Parameters.AddWithValue("@id", orderId);
                    cmd.Parameters.AddWithValue("@rid", RestaurantId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
        private void UpdateOrderStatusWithTime(int orderId, string status, string timeColumn)
        {
            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                // Dynamically build the SQL to include the timestamp if provided
                string timeUpdate = !string.IsNullOrEmpty(timeColumn) ? $", {timeColumn} = GETDATE()" : "";
                string sql = $"UPDATE Orders SET OrderStatus = @status {timeUpdate} WHERE OrderId = @id";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@id", orderId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
        private int UpdateOrderWithSecurity(int orderId, string status)
        {
            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                string sql = "UPDATE Orders SET OrderStatus = @status WHERE OrderId = @id AND RestaurantId = @rid";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@id", orderId);
                    cmd.Parameters.AddWithValue("@rid", RestaurantId);
                    con.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }
        private void NotifyCustomer(int orderId, string status, string driverName = "", string driverPhone = "")
        {
            try
            {
                var hub = GlobalHost.ConnectionManager.GetHubContext<OrderHub>();
                string currentTime = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss");

                // Pass the extra parameters to the Angular method
                hub.Clients.Group("Customer_Order_" + orderId)
                   .orderStatusChanged(orderId, status, currentTime, driverName, driverPhone);
            }
            catch (Exception ex)
            {
                // Log error
            }
        }
        private string GetOrderItemsJson(int orderId)
        {
            if (Session["RestaurantId"] == null)
                throw new HttpException(401, "Authentication failed");

            int restaurantId = Convert.ToInt32(Session["RestaurantId"]);

            DataTable dt = new DataTable();
            using (SqlConnection con = DatabaseHelper.GetConnection())
            {
                string sql = "SELECT ItemName, Quantity, Price, (Quantity*Price) AS Total FROM OrderItems WHERE OrderId=@id AND RestaurantId=@rid";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", orderId);
                    cmd.Parameters.AddWithValue("@rid", restaurantId);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        da.Fill(dt);
                }
            }

            var list = new List<Dictionary<string, object>>();
            foreach (DataRow row in dt.Rows)
            {
                var dict = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                    dict[col.ColumnName] = row[col];
                list.Add(dict);
            }

            return new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(list);
        }

        [WebMethod(EnableSession = true)]
        public static List<Dictionary<string, object>> GetOrderItems(int orderId)
        {
            if (HttpContext.Current.Session == null || HttpContext.Current.Session["RestaurantId"] == null)
                return new List<Dictionary<string, object>>();

            int restaurantId = Convert.ToInt32(HttpContext.Current.Session["RestaurantId"]);
            var list = new List<Dictionary<string, object>>();

            try
            {
                using (SqlConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();
                    // Added KitchenNotes to the SELECT statement
                    string sql = @"
                                    SELECT oi.ItemName, oi.Quantity, oi.Price, (oi.Quantity * oi.Price) AS Total, oi.KitchenNotes
                                    FROM OrderItems oi
                                    INNER JOIN Orders o ON oi.OrderId = o.OrderId
                                    WHERE oi.OrderId = @id AND o.RestaurantId = @rid";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", orderId);
                        cmd.Parameters.AddWithValue("@rid", restaurantId);

                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                var row = new Dictionary<string, object>
                                {
                                    ["ItemName"] = r["ItemName"].ToString(),
                                    ["Quantity"] = Convert.ToInt32(r["Quantity"]),
                                    ["Price"] = Convert.ToDecimal(r["Price"]),
                                    ["Total"] = Convert.ToDecimal(r["Total"]),
                                    // Handle potential NULL values for KitchenNotes
                                    ["KitchenNotes"] = r["KitchenNotes"] != DBNull.Value ? r["KitchenNotes"].ToString() : ""
                                };
                                list.Add(row);
                            }
                        }
                    }
                }
            }
            catch { /* silently return empty list */ }

            return list;
        }
        protected void gvReady_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DropDownList ddl = (DropDownList)e.Row.FindControl("ddlDeliveryStaff");
                if (ddl != null)
                {
                    using (SqlConnection con = DatabaseHelper.GetConnection())
                    {
                        string sql = "SELECT DeliveryPersonId, FullName FROM DeliveryPersons WHERE RestaurantId = @rid AND IsActive = 1";
                        using (SqlCommand cmd = new SqlCommand(sql, con))
                        {
                            cmd.Parameters.AddWithValue("@rid", RestaurantId);
                            con.Open();
                            SqlDataReader reader = cmd.ExecuteReader();
                            ddl.DataSource = reader;
                            ddl.DataTextField = "FullName";
                            ddl.DataValueField = "DeliveryPersonId";
                            ddl.DataBind();
                        }
                    }
                    ddl.Items.Insert(0, new ListItem("-- Select Driver --", "0"));
                }
            }
        }

    }
}