namespace CustomerPortal.Models.Response.cs
{
    public class AddressResponse
    {
        public int AddressId {  get; set; }
        public string FlatNo { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public string Emirates { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;


    }

}