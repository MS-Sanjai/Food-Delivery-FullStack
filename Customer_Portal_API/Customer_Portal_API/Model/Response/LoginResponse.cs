namespace Customer_Portal_API.Model.Response
{
    public class LoginResponse
    {
        public bool Success { get; set; }
        public string FullName { get; set; }=string.Empty;
        public int? CustomerId { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
