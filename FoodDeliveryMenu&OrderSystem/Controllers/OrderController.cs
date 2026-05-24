using FoodDeliveryMenu_OrderSystem2.AppDbContextModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static FoodDeliveryMenu_OrderSystem.Models.OrderrequestModel;

namespace FoodDeliveryMenu_OrderSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly AppDbContext _db = new AppDbContext();
        [HttpPost]
        public IActionResult CreateOrder( OrderRequestModel request)
        {
            if(request.UserId == 0) {
            
            return Ok(new OrderUserResponseModel { isSuccess = false, Message = "Invalid user ID" });
            }

            var newOrder = new TblOrder
            {
                UserId = request.UserId,
                TotalPrice = request.TotalPrice,
                DeliveryAddress = request.DeliveryAddress,
                CreatedAt = DateTime.UtcNow
            };

            _db.TblOrders.Add(newOrder);
            _db.SaveChanges(); 

            
            if (request.OrderItems != null)
            {
                foreach (var item in request.OrderItems)
                {
                    var newOrderItem = new TblOrderItem
                    {
                        OrderId = newOrder.OrderId,
                        MenuItemId = item.MenuId,
                        Quantity = item.Quantity,
                        Price = item.Price
                    };
                    _db.TblOrderItems.Add(newOrderItem);
                }
                _db.SaveChanges(); 
            }

            return Ok(new { isSuccess = true, Message = "Order created successfully", OrderId = newOrder.OrderId });
        }

        [HttpGet]
        public IActionResult GetOrders()
        {
            
            var orders = _db.TblOrders
                .Select(o => new OrderResponseModel
                {
                    OrderId = o.OrderId,
                    UserId = o.UserId ,
                    TotalPrice = o.TotalPrice,
                    DeliveryAddress = o.DeliveryAddress,
                    CreatedAt = o.CreatedAt
                }).ToList();

            return Ok(orders);
        }
        [HttpGet("{id}")]
        public IActionResult GetOrderById(int id)
        {
     
            var order = _db.TblOrders
                .Include(o => o.TblOrderItems)
                .Where(o => o.OrderId == id)
                .Select(o => new OrderResponseModel
                {
                    OrderId = o.OrderId,
                    UserId = o.UserId,
                    TotalPrice = o.TotalPrice,
                    DeliveryAddress = o.DeliveryAddress,
                    CreatedAt = o.CreatedAt,
                    
                    OrderItems = o.TblOrderItems.Select(i => new OrderItemResponseModel
                    {
                        OrderItemsId = i.OrderItemsId,
                        MenuId = i.MenuItemId,
                        Quantity = i.Quantity,
                        Price = i.Price
                    }).ToList()
                }).FirstOrDefault();

            if (order == null)
            {
                return NotFound("Order not found");
            }

            return Ok(order);
        }
    }
}
