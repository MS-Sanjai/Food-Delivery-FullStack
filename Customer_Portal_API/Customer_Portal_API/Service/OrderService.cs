using Customer_Portal_API.Model.Response;
using Customer_Portal_API.sqlHelper;
using CustomerPortal.Interface;
using CustomerPortal.Models.Request;
using CustomerPortal.Models.Response.cs;
using Dapper;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using Stripe;


namespace CustomerPortal.Service
{
    public class OrderService : IOrderService
    {
        private readonly ISqlConnectionFactory _connectionFactory;

        public OrderService(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        }
        public CreateOrderResponse CreatePendingOrder(CreateOrderRequest request)
        {
            var response = new CreateOrderResponse();

            // 1. Validation
            if (request == null || request.CustomerId <= 0 || request.AddressId <= 0 ||
                request.TotalAmount <= 0 || string.IsNullOrEmpty(request.CartItems))
            {
                response.Success = false;
                response.ErrorMessage = "Invalid order data.";
                return response;
            }

            try
            {
                using var conn = _connectionFactory.GetSqlConnection();
                conn.Open();
                using var transaction = conn.BeginTransaction();

                try
                {
                    // 2. Insert Order into Database
                    string orderQuery = @"
                INSERT INTO Orders 
                (CustomerId, AddressId, OrderRef, TotalAmount, PaymentMethod, PaymethodStatus, CreatedDate, RestaurantId, OrderStatus)
                VALUES 
                (@CustomerId, @AddressId, @OrderRef, @TotalAmount, @PaymentMethod, 'PendingPayment', GETDATE(), @RestaurantId, 'Pending');
                SELECT SCOPE_IDENTITY();";

                    int orderId;
                    using (var cmd = new SqlCommand(orderQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@CustomerId", request.CustomerId);
                        cmd.Parameters.AddWithValue("@AddressId", request.AddressId);
                        cmd.Parameters.AddWithValue("@OrderRef", request.OrderRef);
                        cmd.Parameters.AddWithValue("@TotalAmount", request.TotalAmount);
                        cmd.Parameters.AddWithValue("@PaymentMethod", request.PaymentMethod);
                        cmd.Parameters.AddWithValue("@RestaurantId", request.RestaurantId);
                        orderId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // 3. Insert Order Items
                    var cart = JsonConvert.DeserializeObject<Dictionary<string, CartItem>>(request.CartItems);
                    foreach (var item in cart.Values)
                    {
                        string itemQuery = @"INSERT INTO OrderItems (OrderId, MenuItemId, ItemName, Quantity, Price, KitchenNotes)
                                     VALUES (@OrderId, @MenuItemId, @ItemName, @Quantity, @Price, @KitchenNotes)";
                        using var itemCmd = new SqlCommand(itemQuery, conn, transaction);
                        itemCmd.Parameters.AddWithValue("@OrderId", orderId);
                        itemCmd.Parameters.AddWithValue("@MenuItemId", item.MenuItemId);
                        itemCmd.Parameters.AddWithValue("@ItemName", item.ItemName);
                        itemCmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                        itemCmd.Parameters.AddWithValue("@Price", item.Price);
                        itemCmd.Parameters.AddWithValue("@KitchenNotes", (object)item.KitchenNotes ?? DBNull.Value);
                        itemCmd.ExecuteNonQuery();
                    }

                    // 4. STRIPE SPLIT PAYMENT LOGIC
                    if (request.PaymentMethod != "Cash on Delivery")
                    {
                        // A. Fetch Restaurant's Stripe ID from DB
                        string restaurantStripeId = "";
                        string stripeIdQuery = "SELECT StripeAccountId FROM Restaurant WHERE RestaurantId = @rid";
                        using (var sCmd = new SqlCommand(stripeIdQuery, conn, transaction))
                        {
                            sCmd.Parameters.AddWithValue("@rid", request.RestaurantId);
                            var result = sCmd.ExecuteScalar();
                            restaurantStripeId = result != null ? result.ToString() : string.Empty;
                        }

                        if (string.IsNullOrEmpty(restaurantStripeId))
                        {
                            throw new Exception("Restaurant is not configured for card payments.");
                        }

                        // B. Initialize Stripe (Move key to config in Production)
                        StripeConfiguration.ApiKey = "";

                        // Convert to Cents (AED 1.00 = 100 Cents)
                        // Use Math.Round to prevent floating point decimal errors
                        long totalInCents = (long)Math.Round(request.TotalAmount * 100);
                        long platformFeeInCents = (long)Math.Round(totalInCents * 0.10); // Your 10%



                        var options = new PaymentIntentCreateOptions
                        {
                            Amount = totalInCents,
                            Currency = "aed",
                            PaymentMethodTypes = new List<string> { "card" },

                            // The 10% fee stays in your account
                            ApplicationFeeAmount = platformFeeInCents,

                            // The remaining 90% is sent to the restaurant
                            TransferData = new PaymentIntentTransferDataOptions
                            {
                                Destination = restaurantStripeId,
                            },

                            // Attach metadata for tracking in Stripe Dashboard
                            Metadata = new Dictionary<string, string>
                    {
                        { "OrderId", orderId.ToString() },
                        { "RestaurantId", request.RestaurantId.ToString() }
                    }
                        };

                        var service = new PaymentIntentService();
                        PaymentIntent intent = service.Create(options);

                        // Send the ClientSecret back to Angular to initiate the payment UI
                        response.ClientSecret = intent.ClientSecret;
                    }

                    // 5. Success
                    transaction.Commit();
                    response.Success = true;
                    response.OrderId = orderId;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    response.Success = false;
                    response.ErrorMessage = "Database or Stripe error: " + ex.Message;
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.ErrorMessage = "System error: " + ex.Message;
            }

            return response;
        }

        public int UpdatePaymentStatus(int orderId)
        {
            if (orderId < 0)
            {
                return 0;
            }
            else
            {
                try
                {
                    using var conn = _connectionFactory.GetSqlConnection();
                    string query = @"UPDATE  Orders SET OrderStatus=@status WHERE OrderId=@id ";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", orderId);
                        cmd.Parameters.AddWithValue("@status", "PaymentSuceed");
                        conn.Open();
                        int row = cmd.ExecuteNonQuery();
                        return row;
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message, ex);

                }
            }
        }

        public int OrderStatus(int orderId, string newStatus)
        {
            using var conn = _connectionFactory.GetSqlConnection();

            // Determine which time column to update based on the status string
            string timeColumnUpdate = "";
            if (newStatus == "Accepted")
                timeColumnUpdate = ", ConfirmedAt = GETDATE()";
            else if (newStatus == "Ready")
                timeColumnUpdate = ", ReadyAt = GETDATE()";
            else if (newStatus == "Completed")
                timeColumnUpdate = ", DeliveredAt = GETDATE()";

            string query = $@"UPDATE Orders 
                      SET OrderStatus=@orderStatus {timeColumnUpdate}
                      WHERE OrderId=@id";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                cmd.Parameters.AddWithValue("@orderStatus", newStatus);
                cmd.Parameters.AddWithValue("@id", orderId);
                int row = cmd.ExecuteNonQuery();
                return row;
            }
        }

        public string GetOrderStatus(int orderId)
        {
            using var conn = _connectionFactory.GetSqlConnection();
            string query = @"SELECT OrderStatus 
                         FROM Orders 
                         WHERE OrderId = @OrderId";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@OrderId", orderId);
                conn.Open();
                object result = cmd.ExecuteScalar();
                return result?.ToString() ?? "Pending";  // Fallback to Pending if not found
            }

        }

        public int GetRestaurantId(int orderId)
        {
            using var conn = _connectionFactory.GetSqlConnection();
            string query = @"SELECT RestaurantId FROM Orders WHERE OrderId = @id";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@id", orderId);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public OrderResponse GetOrderResponse(int orderId)
        {
            using var conn = _connectionFactory.GetSqlConnection();
            string query = @"
                            SELECT 
                                o.OrderId,
                                res.RestaurantName,
                                res.LogoPath AS RestaurantLogo,
                                addr.AddressLine1 AS Street,
                                addr.AddressLine2 AS Area,
                                addr.AddressLine3 AS City,
                                o.OrderStatus,
                                o.TotalAmount,
                                o.OrderRef AS TransactionId,
                                o.CreatedDate AS OrderDate,
                                o.ConfirmedAt,
                                o.ReadyAt,
                                o.DeliveredAt,
                                o.PickedUpAt,
                                dp.FullName AS DeliveryPersonName,
                                dp.Phone AS DeliveryPersonPhone
                            FROM Orders o
                            LEFT JOIN Restaurant res ON o.RestaurantId = res.RestaurantId
                            LEFT JOIN Address addr ON o.AddressId = addr.AddressId
                            LEFT JOIN DeliveryPersons dp ON o.DeliveryPersonId = dp.DeliveryPersonId
                            WHERE o.OrderId = @Id;

                            SELECT ItemName, Quantity, Price FROM OrderItems WHERE OrderId = @Id;";

            using (var multi = conn.QueryMultiple(query, new { Id = orderId }))
            {
                var order = multi.ReadFirstOrDefault<OrderResponse>();
                if (order != null)
                {
                    order.Items = multi.Read<OrderItemResponse>().ToList();
                }
                return order;
            }
        }

        public List<OrderHistoryResponse> GetOrdersByCustomerId(int customerId)
        {
            using var conn = _connectionFactory.GetSqlConnection();
            string query = @"
                                SELECT 
                                    o.OrderId,
                                    o.OrderRef AS TransactionId,
                                    o.TotalAmount,
                                    o.CreatedDate AS OrderDate,
                                    o.OrderStatus,
                                    r.RestaurantName,
                                    r.LogoPath AS RestaurantLogo
                                FROM Orders o
                                LEFT JOIN Restaurant r ON o.RestaurantId = r.RestaurantId
                                WHERE o.CustomerId = @CustomerId
                                ORDER BY o.CreatedDate DESC";

            conn.Open();
            return conn.Query<OrderHistoryResponse>(query, new { CustomerId = customerId }).ToList();
        }
    }
}
