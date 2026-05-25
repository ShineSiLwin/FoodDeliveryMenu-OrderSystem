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
        public IActionResult CreateOrder(OrderRequestModel request)
        {
           
            if (request.UserId == 0)
            {
                return BadRequest(new { isSuccess = false, Message = "Invalid user ID" });
            }

            
            if (request.OrderItems is null || !request.OrderItems.Any())
            {
                return BadRequest(new { isSuccess = false, Message = "Order must contain at least one item." });
            }

            decimal calculatedTotalPrice = 0;
            var orderItemsList = new List<TblOrderItem>();

         
            foreach (var item in request.OrderItems)
            {
               
                var menuItem = _db.TblMenuItems.FirstOrDefault(m => m.MenuId == item.MenuId);

                if (menuItem is null)
                {
                    return NotFound(new { isSuccess = false, Message = $"Menu item with ID {item.MenuId} not found." });
                }

                
                decimal itemPrice = menuItem.Price ?? 0;

               
                calculatedTotalPrice += itemPrice * item.Quantity;

                
                orderItemsList.Add(new TblOrderItem
                {
                    MenuItemId = item.MenuId,
                    Quantity = item.Quantity,
                    Price = itemPrice 
                });
            }


            var newOrder = new TblOrder
            {
                UserId = request.UserId,
                TotalPrice = calculatedTotalPrice, 
                DeliveryAddress = request.DeliveryAddress,
                CreatedAt = DateTime.Now
            };

            _db.TblOrders.Add(newOrder);
            _db.SaveChanges();

         
            foreach (var orderItem in orderItemsList)
            {
                orderItem.OrderId = newOrder.OrderId;
                _db.TblOrderItems.Add(orderItem);
            }
            _db.SaveChanges();

           
            return Ok(new
            {
                isSuccess = true,
                Message = "Order created successfully",
                OrderId = newOrder.OrderId,
                TotalPrice = calculatedTotalPrice 
            });
        }

        [HttpGet]
        public IActionResult GetOrders()
        {
            
            var orders = _db.TblOrders
                .Include(o => o.TblOrderItems)
                .Select(o => new OrderResponseModel
                {
                    OrderId = o.OrderId,
                    UserId = o.UserId,
              
                    DeliveryAddress = o.DeliveryAddress,
                    CreatedAt = o.CreatedAt ?? DateTime.Now,

                   
                    OrderItems = o.TblOrderItems.Select(i => new OrderItemResponseModel
                    {
                        OrderItemsId = i.OrderItemsId,
                        MenuId = i.MenuItemId,
                        Quantity = i.Quantity,
                        Price = i.Price 
                    }).ToList()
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
