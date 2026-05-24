namespace FoodDeliveryMenu_OrderSystem.Models
{
    public class CategoryrequestModel
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class CategoryResponseModel
    {
        public bool isSuccess { get; set; }
        public string Message { get; set; }
    }
}
