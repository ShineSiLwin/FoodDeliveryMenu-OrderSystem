using FoodDeliveryMenu_OrderSystem2.AppDbContextModels;

namespace FoodDeliveryMenu_OrderSystem.Models
{
    public class UserRequestModel
    {
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public int Phone { get; set; }
        public string Address { get; set; } = null!;
        public DateTime? Created_at { get; set; }

    }

    public class UserResponseModel
    {
        public bool isSuccess { get; set; } 
        public string Message { get; set; }
    }

    public class UserResponseDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = null!;
        public string Email { get; set; }
        public int Phone { get; set; }
        public string Address { get; set; }
        public List<OrderHistoryDto> OrderHistory { get; set; } 
    }

    public class OrderHistoryDto
    {
        public int OrderId { get; set; }
        public DateTime? OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
       
    }

    public class UserPatchRequestModel
    {
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public int Phone { get; set; }
        public string? Address { get; set; }
    }

    public class UserUpdateResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = null!;
        public TblUser? Data { get; set; }
    }
}
