namespace Customer_Portal_API.Model.Response
{
    public class OrderHistoryResponse
    {
        public int OrderId { get; set; }

        // This maps to OrderRef in your DB
        public string TransactionId { get; set; } = string.Empty;

        public decimal TotalAmount { get; set; }

        public DateTime OrderDate { get; set; }

        public string OrderStatus { get; set; } = string.Empty;

        public string RestaurantName { get; set; } = string.Empty;

        // Path to the restaurant image
        public string RestaurantLogo { get; set; } = string.Empty;
    }
}
