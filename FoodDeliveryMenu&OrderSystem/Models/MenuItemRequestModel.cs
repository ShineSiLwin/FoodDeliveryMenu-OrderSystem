namespace FoodDeliveryMenu_OrderSystem.Models
{
    public class MenuItemRequestModel
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        public bool IsAvailable { get; set; }
    }

    public class MenuItemResponseModel
    {
        public bool isSuccess { get; set; }
        public string Message { get; set; }
    }
}
