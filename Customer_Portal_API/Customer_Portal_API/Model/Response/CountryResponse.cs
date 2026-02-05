using System.Collections.Generic;

namespace CustomerPortal.Models.Response.cs
{
    public class CountryResponse
    {
        public int CountryId { get; set; }
        public string Name { get; set; }
        public List<EmirateResponse> Emirates { get; set; } = new List<EmirateResponse>();
    }
    public class EmirateResponse
    {
        public int EmiratesId { get; set; }
        public string Name { get; set; }
    }
}