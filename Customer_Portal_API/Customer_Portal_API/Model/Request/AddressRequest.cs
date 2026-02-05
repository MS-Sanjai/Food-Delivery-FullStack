namespace CustomerPortal.Models.Request
{
    public class AddressRequest
    {
        public string FlatNo { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;

        public int EmiratesId {  get; set; }
        public int CountryId {  get; set; }

    }
}