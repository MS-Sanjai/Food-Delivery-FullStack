using CustomerPortal.Interface;
using CustomerPortal.Models.Request;
using Microsoft.AspNetCore.Mvc;
using System.Web.Http;
using FromBodyAttribute = Microsoft.AspNetCore.Mvc.FromBodyAttribute;
using HttpGetAttribute = Microsoft.AspNetCore.Mvc.HttpGetAttribute;
using HttpPostAttribute = Microsoft.AspNetCore.Mvc.HttpPostAttribute;
using RouteAttribute = Microsoft.AspNetCore.Mvc.RouteAttribute;

namespace Customer_Portal_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        [Route("orders/create")]
        public ActionResult InsertCustomerOrder([FromBody] CreateOrderRequest request)
        {
            if (request == null)
                return BadRequest("Request body cannot be null.");

            var response = _orderService.CreatePendingOrder(request);

            if (!response.Success)
                return BadRequest(response.ErrorMessage ?? "Failed to create order.");

            return Ok(response);
        }

        [HttpPost]
        [Route("status/{orderId}")]
        public ActionResult UpdateOrderStatus(int orderId)
        {
            int row = _orderService.UpdatePaymentStatus(orderId);
            return Ok(row);
        }

        [HttpPost]
        [Route("update/order-status")]
        public ActionResult UpdateOrderStatusSignalR(OrderStatusRequest request)
        {
            int row = _orderService.OrderStatus(
             request.OrderId,
             request.OrderStatus);
            return Ok(row);
        }

        [HttpGet]
        [Route("orders/{orderId}/status")]
        public ActionResult GetOrderStatus(int orderId)
        {
            if (orderId <= 0)
                return BadRequest("Invalid order ID");

            try
            {
                string status = _orderService.GetOrderStatus(orderId);
                return Ok(status); 
            }
            catch (Exception)
            {
                throw new Exception();
            }
        }

        [HttpGet]
        [Route("order/restaurant/{orderId}")]
        public ActionResult GetRestaurantidByOrderId(int orderId)
        {
            int row = _orderService.GetRestaurantId(orderId);
            return Ok(row);
        }

        [HttpGet]
        [Route("order/{orderId}")]
        public ActionResult GetOrder(int orderId)
        {
            var response = _orderService.GetOrderResponse(orderId);
            return Ok(response);
        }

        [HttpGet("customer/{customerId}")]
        public IActionResult GetCustomerOrders(int customerId)
        {
            var orders = _orderService.GetOrdersByCustomerId(customerId);
            return Ok(orders);
        }
    }
}
