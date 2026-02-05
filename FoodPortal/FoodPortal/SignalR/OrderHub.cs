using Microsoft.AspNet.SignalR;
using System.Threading.Tasks;

namespace FoodPortal.SignalR
{
    [Microsoft.AspNet.SignalR.Hubs.HubName("orderHub")]
    public class OrderHub :Hub
    {
        public void NotifyNewOrder(string message)
        {
            Clients.All.receiveOrder(message);
        }
        public void UpdateOrderStatus(int orderId, string status)
        {
            Clients.All.updateStatus(orderId, status);
        }

        public void JoinOrderGroup(int orderId)
        {
            Groups.Add(Context.ConnectionId, "Customer_Order_" + orderId);
        }
        public void JoinRestaurantGroup(int restaurantId)
        {
            Groups.Add(Context.ConnectionId, "Restaurant_" + restaurantId);
        }

        // Restaurant staff joins their restaurant group

    }
}