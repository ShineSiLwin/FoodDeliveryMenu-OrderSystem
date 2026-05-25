using FoodDeliveryMenu_OrderSystem.Models;
using FoodDeliveryMenu_OrderSystem2.AppDbContextModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FoodDeliveryMenu_OrderSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuItemController : ControllerBase
    {
        private readonly AppDbContext _db = new AppDbContext();
        [HttpGet]
        public IActionResult GetAllMenuItems()
        {
            List<TblMenuItem> menuItems = _db.TblMenuItems.ToList();
            List<MenuItemRequestModel> menuItemModels = new List<MenuItemRequestModel>();
            foreach (TblMenuItem item in menuItems) { 
                MenuItemRequestModel Menu = new MenuItemRequestModel()
                {
                    CategoryId = item.CategoryId ?? 0,
                    Name = item.Name ?? string.Empty,
                    Description = item.Description ?? string.Empty,
                    Price = item.Price ?? 0,
                    ImageUrl = item.ImageUrl ?? string.Empty,
                    IsAvailable = item.IsAvailable ?? false
                };
                menuItemModels.Add(Menu);
            }
            return Ok(menuItemModels);
        }

        [HttpGet("{id}")]
        public IActionResult GetMenuItemById(int id)
        {
            TblMenuItem menuItem = _db.TblMenuItems.FirstOrDefault(x => x.MenuId == id);
            if (menuItem == null)
            {
                return NotFound("Menu item not found");
            }

            MenuItemRequestModel model = new MenuItemRequestModel()
            {
                CategoryId = menuItem.CategoryId ?? 0,
                Name = menuItem.Name ?? string.Empty,
                Description = menuItem.Description ?? string.Empty,
                Price = menuItem.Price ?? 0,
                ImageUrl = menuItem.ImageUrl ?? string.Empty,
                IsAvailable = menuItem.IsAvailable ?? false
            };

            return Ok(model);
        }

        [HttpPost]
        public IActionResult CreateMenuItem(MenuItemRequestModel menuItemModel)
        {
            TblMenuItem menuItem = new TblMenuItem
            {
                CategoryId = menuItemModel.CategoryId,
                Name = menuItemModel.Name,
                Description = menuItemModel.Description,
                Price = menuItemModel.Price,
                ImageUrl = menuItemModel.ImageUrl,
                IsAvailable = menuItemModel.IsAvailable,
                CreatedAt = DateTime.Now
            };
            _db.TblMenuItems.Add(menuItem);
            _db.SaveChanges();
            return StatusCode(201, new MenuItemResponseModel { isSuccess = true, Message = "Menu item created successfully" });
        }

        [HttpPut("{id}")]
        public IActionResult UpdateMenuItem(int id, MenuItemRequestModel menuItemModel)
        {
            TblMenuItem menuItem = _db.TblMenuItems.FirstOrDefault(x => x.MenuId == id);
            if (menuItem == null)
            {
                return NotFound("Menu item not found");
            }

            menuItem.CategoryId = menuItemModel.CategoryId;
            menuItem.Name = menuItemModel.Name;
            menuItem.Description = menuItemModel.Description;
            menuItem.Price = menuItemModel.Price;
            menuItem.ImageUrl = menuItemModel.ImageUrl;
            menuItem.IsAvailable = menuItemModel.IsAvailable;
            

            _db.SaveChanges();
            return Ok(new MenuItemResponseModel { isSuccess = true, Message = "Menu item updated successfully" });
        }

        [HttpPatch("{id}")]
        public IActionResult PatchMenuItem(int id, MenuItemPatchRequestModel requestModel)
        {
           
            var item = _db.TblMenuItems.FirstOrDefault(x => x.MenuId == id);
            if (item is null)
            {
                return NotFound(new MenuItemUpdateResponseModel
                {
                    IsSuccess = false,
                    Message = "Menu item not found"
                });
            }

            int count = 0;

           
            if (requestModel.CategoryId.HasValue && requestModel.CategoryId > 0)
            {
                count++;
                item.CategoryId = requestModel.CategoryId;
            }

           
            if (!string.IsNullOrEmpty(requestModel.Name) && requestModel.Name != "string")
            {
                count++;
                item.Name = requestModel.Name;
            }

           
            if (!string.IsNullOrEmpty(requestModel.Description) && requestModel.Description != "string")
            {
                count++;
                item.Description = requestModel.Description;
            }

        
            if (requestModel.Price.HasValue)
            {
                count++;
                item.Price = requestModel.Price;
            }


            if (!string.IsNullOrEmpty(requestModel.ImageUrl) && requestModel.ImageUrl != "string")
            {
                count++;
                item.ImageUrl = requestModel.ImageUrl;
            }

            
            if (requestModel.IsAvailable.HasValue)
            {
                count++;
                item.IsAvailable = requestModel.IsAvailable;
            }

           
            if (count == 0)
            {
                return BadRequest(new MenuItemUpdateResponseModel
                {
                    IsSuccess = false,
                    Message = "No valid fields provided for update."
                });
            }

           
            var result = _db.SaveChanges();

            
            return Ok(new MenuItemUpdateResponseModel
            {
                IsSuccess = true,
                Message = result > 0 ? "Menu item updated successfully" : "No changes saved",
                Data = item
            });
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteMenuItem(int id)
        {
            TblMenuItem menuItem = _db.TblMenuItems.FirstOrDefault(x => x.MenuId == id);
            if (menuItem == null)
            {
                return NotFound("Menu item not found");
            }

            _db.TblMenuItems.Remove(menuItem);
            _db.SaveChanges();
            return Ok(new MenuItemResponseModel { isSuccess = true, Message = "Menu item deleted successfully" });
        }

    }
}
