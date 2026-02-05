using System.Collections.Generic;

namespace CustomerPortal.Models.Response.cs
{
    public class CustomerResponse
    {
        public int CustomerId {  get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
       
        public List<AddressResponse> Address { get; set; }

    }

}