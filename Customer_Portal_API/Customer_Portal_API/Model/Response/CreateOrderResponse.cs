namespace CustomerPortal.Models.Response.cs
{
    public class CreateOrderResponse
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }=string.Empty;
        public int OrderId { get; set; }
        public string ClientSecret { get; set; } = string.Empty;
    }
}