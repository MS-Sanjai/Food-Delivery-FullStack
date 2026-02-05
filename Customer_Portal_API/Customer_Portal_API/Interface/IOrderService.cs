using Customer_Portal_API.Model.Response;
using CustomerPortal.Models.Request;
using CustomerPortal.Models.Response.cs;

namespace CustomerPortal.Interface
{
    public  interface IOrderService
    {
        CreateOrderResponse CreatePendingOrder(CreateOrderRequest request);
        int UpdatePaymentStatus(int orderId);
        int OrderStatus(int orderId, string newStatus);
        string GetOrderStatus(int orderId);
        int GetRestaurantId(int orderId);
        OrderResponse GetOrderResponse(int orderId);
        List<OrderHistoryResponse> GetOrdersByCustomerId(int customerId);
    }
}
