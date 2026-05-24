namespace FoodDeliveryMenu_OrderSystem.Models
{
    public class OrderrequestModel
    {
        public class OrderRequestModel
        {
            public int UserId { get; set; }
            public decimal TotalPrice { get; set; }
            public string DeliveryAddress { get; set; }

           
            public List<OrderItemRequestModel> OrderItems { get; set; }
        }

        public class OrderItemRequestModel
        {
            public int MenuId { get; set; }
            public int Quantity { get; set; } 
            public decimal Price { get; set; }
        }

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
            public decimal Price { get; set; }
        }

        public class OrderUserResponseModel
        {
            public bool isSuccess { get; set; }
            public string Message { get; set; } = string.Empty;
        }
    }
}
