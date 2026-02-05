namespace CustomerPortal.Models.Request
{
    public class CreateOrderRequest
    {
        public int CustomerId { get; set; }
        public int AddressId { get; set; }
        public int RestaurantId { get; set; }
        public string OrderRef { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string CartItems { get; set; } = string.Empty;
    }
}