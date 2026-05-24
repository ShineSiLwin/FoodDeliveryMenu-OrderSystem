using FoodDeliveryMenu_OrderSystem.Models;
using FoodDeliveryMenu_OrderSystem2.AppDbContextModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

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
            List<TblUser> users = _db.TblUsers.ToList();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public IActionResult GetUserById(int id)
        {
            TblUser user = _db.TblUsers.FirstOrDefault(u => u.UserId == id);
            if (user is null)
            {
                return NotFound("User not found");
            }
            return Ok(user);
        }

        [HttpPost]
        public IActionResult CreateUser(TblUser user)
        {
            UserRequestModel userModel = new UserRequestModel
            {
                UserName = user.UserName,
                Email = user.Email,
                Password = user.Password,
                Phone = user.Phone,
                Address = user.Address,
                Created_at = DateTime.Now
            };

            _db.TblUsers.Add(user);
            _db.SaveChanges();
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
