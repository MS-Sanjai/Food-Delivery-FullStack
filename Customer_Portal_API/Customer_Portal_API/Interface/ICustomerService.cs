using Customer_Portal_API.Model.Response;
using CustomerPortal.Models.Request;
using CustomerPortal.Models.Response.cs;

namespace CustomerPortal.Interface
{
    public  interface ICustomerService
    {
        CustomerResponse GetCustomer(int customerId);
        int AddCustomerAddress(int customerId, AddressRequest addressRequest);
        List<CountryResponse> GetLocations();
        List<CategoryResponse> GetCategory();
        int UpdateAddressByDeactivatingOld(int customerId, int oldAddressId, AddressRequest addressRequest);
        List<AddressResponse> GetAddressesByCustomerId(int customerId);
    }
}
