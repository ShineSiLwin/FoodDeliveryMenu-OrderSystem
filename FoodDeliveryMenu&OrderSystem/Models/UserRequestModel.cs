namespace FoodDeliveryMenu_OrderSystem.Models
{
    public class UserRequestModel
    {
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public int Phone { get; set; }
        public string Address { get; set; } = null!;
        public DateTime Created_at { get; set; }

    }

    public class UserResponseModel
    {
        public bool isSuccess { get; set; } 
        public string Message { get; set; }
    }
}
