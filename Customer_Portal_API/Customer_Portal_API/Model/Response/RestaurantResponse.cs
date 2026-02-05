using System.Collections.Generic;

namespace CustomerPortal.Models.Response.cs
{
    public class RestaurantResponse
    {
        public int RestaurantId {  get; set; }
        public string Code { get; set; }=string.Empty;
        public string RestaurantName { get; set; } = string.Empty;
        public string Mobile {  get; set; } = string.Empty;
        public string Tel { get; set; } = string.Empty;
        public string Whatsapp { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;
        public string Emirates { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public List<MenuItemsResponse> MenuItems { get; set; } 
        public string? RestaurantImageUrl { get; set; } = string.Empty;
        public string? CoverImageUrl { get; set; } = string.Empty;
        public string ItemType {  get; set; } = string.Empty;
        public string SpecialOffer {  get; set; } = string.Empty;

    }

    public class MenuItemsResponse
    {
        public int RestaurantId { get; set; }
        public int MenuItemId { get; set; }
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string ItemNameArabic { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ItemType { get; set; } = string.Empty;
        public string? Image { get; set; } = string.Empty;
        public decimal PriceLarge {  get; set; }    
        public decimal PriceSmall { get; set; }
        public decimal PriceMedium {  get; set; }
        public string Status { get; set; } = string.Empty;
        public int Quantity {  get; set; }
        public string MenuCategory { get; set; } = string.Empty;
        public string SubCategory { get; set; } = string.Empty;
        public List<string> DefaultKitchenNotes { get; set; } = new List<string>();

    }
}