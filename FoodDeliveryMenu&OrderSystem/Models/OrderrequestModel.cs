using FoodDeliveryMenu_OrderSystem2.AppDbContextModels;

namespace FoodDeliveryMenu_OrderSystem.Models
{
    public class OrderrequestModel
    {


        public class OrderResponseModel
        {
            public int OrderId { get; set; }
            public int UserId { get; set; }
            public decimal TotalPrice { get; set; }
            public string DeliveryAddress { get; set; }
            public DateTime? CreatedAt { get; set; }
            public List<OrderItemResponseModel> OrderItems { get; set; } 
        }

        public class OrderItemResponseModel
        {
            public int OrderItemsId { get; set; }
            public int MenuId { get; set; }
            public int Quantity { get; set; }
            public decimal? Price { get; set; }
        }

        public class OrderUserResponseModel
        {
            public bool isSuccess { get; set; }
            public string Message { get; set; } = string.Empty;
        }

        //public class UserPatchRequestModel
        //{
        //    public string? UserName { get; set; }
        //    public string? Email { get; set; }
        //    public string? Password { get; set; }
        //    public int Phone { get; set; }
        //    public string? Address { get; set; }
        //}

        //public class UserUpdateResponseModel
        //{
        //    public bool IsSuccess { get; set; }
        //    public string Message { get; set; } = null!;
        //    public TblUser? Data { get; set; } 
        //}


        public class OrderRequestModel
        {
            public int UserId { get; set; }
            public string DeliveryAddress { get; set; } = null!;
            public List<OrderItemRequestModel> OrderItems { get; set; } = new();
        }

        public class OrderItemRequestModel
        {
            public int MenuId { get; set; }
            public int Quantity { get; set; }
            // 🛑 ဒီမှာ Price field ကို ဖြုတ်ပစ်လိုက်ပြီမို့ တိုက်ရိုက်ရိုက်ထည့်စရာ မလိုတော့ပါဘူး
        }
    }
}
