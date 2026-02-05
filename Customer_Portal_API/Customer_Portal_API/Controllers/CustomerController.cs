using Customer_Portal_API.Model.Response;
using CustomerPortal.Interface;
using CustomerPortal.Models.Request;
using CustomerPortal.Models.Response.cs;
using Microsoft.AspNetCore.Mvc;

namespace Customer_Portal_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet("byId/{customerId}")]
        public ActionResult<CustomerResponse> GetCustomerById(int customerId)
        {
            if (customerId <= 0)
            {
                return BadRequest("Customer ID must be positive");
            }

            var customer = _customerService.GetCustomer(customerId);

            if (customer == null)
            {
                return NotFound();
            }

            return Ok(customer);
        }


        [HttpGet("{customerId}/addresses")]
        public IActionResult GetAddresses(int customerId)
        {
            try
            {
                var addresses = _customerService.GetAddressesByCustomerId(customerId);
                return Ok(addresses);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("{customerId}/address")]
        public ActionResult<int> AddCustomerAddress(int customerId, [FromBody] AddressRequest request)
        {
            if (customerId <= 0)
            {
                return BadRequest("Invalid customer ID");
            }

            if (request == null)
            {
                return BadRequest("Address data is required");
            }

            int newAddressId = _customerService.AddCustomerAddress(customerId, request);
            return Ok(newAddressId);
        }



        [HttpGet("locations")]
        public ActionResult<List<CountryResponse>> GetLocations()
        {
            var locations = _customerService.GetLocations();
            return Ok(locations);
        }

        [HttpGet("Categories")]
        public ActionResult<List<CategoryResponse>> GetCategories()
        {
            var categories = _customerService.GetCategory();
            string baseURL = $"{Request.Scheme}://{Request.Host}";
            baseURL = baseURL.TrimEnd('/');
            foreach (var category in categories)
            {
                if (!string.IsNullOrEmpty(category.ImageUrl))
                {
                    category.ImageUrl = $"{baseURL}{category.ImageUrl}";

                }

            }
            return Ok(categories);
        }

        [HttpPost("UpdateAddress/{customerId}/{addressId}")]

        public ActionResult UpdateAddress(int customerId, int addressId, [FromBody] AddressRequest request)
        {
            if (customerId <= 0 && addressId <= 0)
            {
                return BadRequest("Invalid customer ID");
            }

            if (request == null)
            {
                return BadRequest("Address data is required");
            }

            int newAddressId = _customerService.UpdateAddressByDeactivatingOld(customerId, addressId, request);
            return Ok(newAddressId);
        }

    }
}