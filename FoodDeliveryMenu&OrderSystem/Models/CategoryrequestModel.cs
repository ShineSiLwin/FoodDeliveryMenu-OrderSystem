using FoodDeliveryMenu_OrderSystem2.AppDbContextModels;

namespace FoodDeliveryMenu_OrderSystem.Models
{
    public class CategoryrequestModel
    {
        public string CategoryName { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class CategoryResponseModel
    {
        public bool isSuccess { get; set; }
        public string Message { get; set; }
    }

    public class CategoryResponseDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = null!;
        public string ImageUrl { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public List<MenuItemDto> MenuItems { get; set; } 
    }

    public class MenuItemDto
    {
        public int MenuItemId { get; set; }
        public string MenuItemName { get; set; } = null!; 
        public decimal? Price { get; set; }
    }

    public class CategoryPatchRequestModel
    {
        public string? CategoryName { get; set; }
        public string? ImageUrl { get; set; }
    }

    public class CategoryUpdateResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = null!;
        public TblCategory? Data { get; set; }
    }
}
