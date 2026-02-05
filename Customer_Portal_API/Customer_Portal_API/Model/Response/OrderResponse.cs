namespace CustomerPortal.Models.Response.cs
{
    public class OrderResponse
    {
        public int OrderId { get; set; }
        public string RestaurantName { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public string Emirates { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;
        public string OrderStatus { get; set; } = string.Empty;

        public DateTime? ConfirmedAt { get; set; }
        public DateTime? ReadyAt { get; set; }
        public DateTime? DeliveredAt { get; set; }
        public DateTime? PickedUpAt { get; set; }
        public decimal TotalAmount { get; set; }        
        public string DeliveryPersonName { get; set; } = string.Empty;
        public string DeliveryPersonPhone {  get; set; } = string.Empty;
        public List<OrderItemResponse> Items { get; set; } = new List<OrderItemResponse>();
    }

    public class OrderItemResponse
    {
        public string ItemName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}