namespace Customer_Portal_API.Model.Response
{
    public class CategoryResponse
    {
        public int CategoryId {  get; set; }
        public int RestaurantId {  get; set; }
        public string CategoryName { get; set; }=string.Empty;
        public string? ImageUrl {  get; set; }= string.Empty;
        public string? ImageFileName { get; set; } = string.Empty;
        public string? ImageContentType { get; set; } = string.Empty;
    }
}
