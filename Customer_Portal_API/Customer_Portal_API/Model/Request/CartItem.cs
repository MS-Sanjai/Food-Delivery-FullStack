using Newtonsoft.Json;

namespace CustomerPortal.Models.Request
{
    public class CartItem
    {

        public int? MenuItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public string KitchenNotes { get; set; } = string.Empty;
    }
}