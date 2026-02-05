using CustomerPortal.Models.Response.cs;

namespace CustomerPortal.Interface
{
    public interface IRestaurantService
    {
         List<RestaurantResponse> GetRestaurants();
        List<MenuItemsResponse> GetMenuItems(int restaurantId);
        RestaurantResponse GetRestaurantById(int restaurantId);
        List<RestaurantResponse> GetRestaurantsByCategory(string categoryName);
    }
}
