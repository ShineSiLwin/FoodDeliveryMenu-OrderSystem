using FoodDeliveryMenu_OrderSystem.Models;
using FoodDeliveryMenu_OrderSystem2.AppDbContextModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static FoodDeliveryMenu_OrderSystem.Models.OrderrequestModel;

namespace FoodDeliveryMenu_OrderSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _db = new AppDbContext();

        [HttpGet]
        public IActionResult GetAllUser()
        {
            
            var users = _db.TblUsers
                            .Include(u => u.TblOrders)
                            .ToList();

            
            var userDtos = users.Select(user => new UserResponseDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                Email = user.Email,
                Phone = user.Phone,
                Address = user.Address,
                OrderHistory = user.TblOrders.Select(order => new OrderHistoryDto
                {
                    OrderId = order.OrderId, 
                    OrderDate = order.CreatedAt,
                    TotalAmount = order.TotalPrice

                }).ToList()
            }).ToList();

            return Ok(userDtos);
        }
        [HttpGet("{id}")]
        public IActionResult GetUserById(int id)
        {
            
            var user = _db.TblUsers
                            .Include(u => u.TblOrders)
                            .FirstOrDefault(u => u.UserId == id);

        
            if (user is null)
            {
                return NotFound("User not found");
            }

            var userDto = new UserResponseDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                Email = user.Email,
                Phone = user.Phone,
                Address = user.Address,
                OrderHistory = user.TblOrders.Select(order => new OrderHistoryDto
                {
                    OrderId = order.OrderId,
                    OrderDate = order.CreatedAt,
                    TotalAmount = order.TotalPrice
                }).ToList()
            };

           
            return Ok(userDto);
        }

        [HttpPost]
        public IActionResult CreateUser(UserRequestModel requestModel)
        {
            TblUser user = new TblUser
            {
                UserName = requestModel.UserName,
                Email = requestModel.Email,
                Password = requestModel.Password,
                Phone = requestModel.Phone,
                Address = requestModel.Address,
                CreatedAt = DateTime.Now 
            };

            _db.TblUsers.Add(user);
            int result = _db.SaveChanges();

            return StatusCode(201, new UserResponseModel { isSuccess = true, Message = "User created successfully" });
        }

        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, TblUser user)
        {
            TblUser existingUser = _db.TblUsers.FirstOrDefault(u => u.UserId == id);
            if (existingUser is null)
            {
                return NotFound("User not found");
            }

            existingUser.UserName = user.UserName;
            existingUser.Email = user.Email;
            existingUser.Password = user.Password;
            existingUser.Phone = user.Phone;
            existingUser.Address = user.Address;

            _db.SaveChanges();
            return Ok(new UserResponseModel { isSuccess = true, Message = "User updated successfully" });
        }


        [HttpPatch("{id}")]
        public IActionResult PatchUser(int id, UserPatchRequestModel requestModel)
        {
           
            var item = _db.TblUsers.FirstOrDefault(x => x.UserId == id);
            if (item is null)
            {
                return NotFound(new UserUpdateResponseModel
                {
                    IsSuccess = false,
                    Message = "User not found"
                });
            }

            int count = 0;

            
            if (!string.IsNullOrEmpty(requestModel.UserName) && requestModel.UserName != "string")
            {
                count++;
                item.UserName = requestModel.UserName;
            }
            if (!string.IsNullOrEmpty(requestModel.Email) && requestModel.Email != "string")
            {
                count++;
                item.Email = requestModel.Email;
            }
            if (!string.IsNullOrEmpty(requestModel.Password) && requestModel.Password != "string")
            {
                count++;
                item.Password = requestModel.Password;
            }
            if (requestModel.Phone > 0) 
            {
                count++;
                item.Phone = requestModel.Phone;
            }
            if (!string.IsNullOrEmpty(requestModel.Address) && requestModel.Address != "string")
            {
                count++;
                item.Address = requestModel.Address;
            }

          
            if (count == 0)
            {
                return BadRequest(new UserUpdateResponseModel
                {
                    IsSuccess = false,
                    Message = "Invalid data. No fields provided for update."
                });
            }

            
            var result = _db.SaveChanges();

            return Ok(new UserUpdateResponseModel
            {
                IsSuccess = true, 
                Message = result > 0 ? "User updated successfully" : "No changes saved (Data is identical)",
                Data = item 
            });
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            TblUser existingUser = _db.TblUsers.FirstOrDefault(u => u.UserId == id);
            if (existingUser is null)
            {
                return NotFound("User not found");
            }
            _db.TblUsers.Remove(existingUser);
            _db.SaveChanges();
            return Ok(new UserResponseModel { isSuccess = true, Message = "User deleted successfully" });
        }

        }
}
