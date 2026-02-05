using CustomerPortal.Interface;
using CustomerPortal.Models.Response.cs;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using System.Web.Http;
using HttpGetAttribute = Microsoft.AspNetCore.Mvc.HttpGetAttribute;
using RouteAttribute = Microsoft.AspNetCore.Mvc.RouteAttribute;

namespace Customer_Portal_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RestaurantController : ControllerBase
    {
        private readonly IRestaurantService _restaurantService;

        public RestaurantController(IRestaurantService service)
        {
            _restaurantService = service;
        }

        [HttpGet]
        [Route("restaurant")]
        public ActionResult<List<RestaurantResponse>> getAll()
        {
            var restaurantResponses = _restaurantService.GetRestaurants();
            string baseURL = $"{Request.Scheme}://{Request.Host}";
            baseURL = baseURL.TrimEnd('/');
            foreach (var restaurant in restaurantResponses)
            {
                if (!string.IsNullOrEmpty(restaurant.CoverImageUrl) && !string.IsNullOrEmpty(restaurant.RestaurantImageUrl))
                {
                    restaurant.RestaurantImageUrl = $"{baseURL}{restaurant.RestaurantImageUrl}";
                    restaurant.CoverImageUrl = $"{baseURL}{restaurant.CoverImageUrl}";
                }
                foreach (var menuItem in restaurant.MenuItems)
                {
                    if (!string.IsNullOrEmpty(menuItem.Image))
                    {
                        menuItem.Image = $"{baseURL}{menuItem.Image}";
                    }
                }
            }

            return Ok(restaurantResponses);
        }

        [HttpGet]
        [Route("menuItems/{id}")]
        public ActionResult<List<MenuItemsResponse>> getMenuItems(int id)
        {

            var items = _restaurantService.GetMenuItems(id);
            string baseURL = $"{Request.Scheme}://{Request.Host}";
            baseURL = baseURL.TrimEnd('/');
            foreach (var item in items)
            {
                if (!string.IsNullOrEmpty(item.Image))
                {
                    item.Image = $"{baseURL}{item.Image}";
                }
            }
            return Ok(items);
        }

        [HttpGet]
        [Route("restaurantById/{id}")]
        public ActionResult getRestaurantById(int id)
        {

            var restaurants = _restaurantService.GetRestaurantById(id);
            string baseURL = $"{Request.Scheme}://{Request.Host}";
            baseURL = baseURL.TrimEnd('/');
            if (!string.IsNullOrEmpty(restaurants.CoverImageUrl))
            {
                restaurants.CoverImageUrl = $"{baseURL}{restaurants.CoverImageUrl}";
            }
            return Ok(restaurants);
        }

        [HttpGet]
        [Route("RestaurantByCategory/{categoryName}")]
        public ActionResult GetRestaurantCategoryName(string categoryName)
        {
            var restaurantResponses = _restaurantService.GetRestaurantsByCategory(categoryName);
            string baseURL = $"{Request.Scheme}://{Request.Host}";
            baseURL = baseURL.TrimEnd('/');
            foreach (var restaurant in restaurantResponses)
            {
                if (!string.IsNullOrEmpty(restaurant.CoverImageUrl) && !string.IsNullOrEmpty(restaurant.RestaurantImageUrl))
                {
                    restaurant.RestaurantImageUrl = $"{baseURL}{restaurant.RestaurantImageUrl}";
                    restaurant.CoverImageUrl = $"{baseURL}{restaurant.CoverImageUrl}";
                }
               
            }

            return Ok(restaurantResponses);

        }
    }
}
