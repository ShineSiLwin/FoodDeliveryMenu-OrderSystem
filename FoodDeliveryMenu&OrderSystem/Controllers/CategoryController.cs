using FoodDeliveryMenu_OrderSystem.Models;
using FoodDeliveryMenu_OrderSystem2.AppDbContextModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodDeliveryMenu_OrderSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly AppDbContext _db = new AppDbContext();

        [HttpGet]
        public IActionResult GetAllCategory()
        {
           
            var categories = _db.TblCategories
                                .Include(c => c.TblMenuItems)
                                .ToList();

        
            var categoryDtos = categories.Select(cat => new CategoryResponseDto
            {
                CategoryId = cat.CategoryId,
                CategoryName = cat.CategoryName,
                ImageUrl = cat.ImageUrl,
                CreatedAt = cat.CreatedAt,
                MenuItems = cat.TblMenuItems.Select(item => new MenuItemDto
                {
                    MenuItemId = item.MenuId,
                    MenuItemName = item.Name, 
                    Price = item.Price
                }).ToList()
            }).ToList();

            return Ok(categoryDtos);
        }

        [HttpGet("{id}")]
        public IActionResult GetCategory(int id)
        {
         
            var category = _db.TblCategories
                                .Include(c => c.TblMenuItems)
                                .FirstOrDefault(c => c.CategoryId == id);

          
            if (category is null)
            {
                return NotFound("Category not found");
            }

            var categoryDto = new CategoryResponseDto
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                ImageUrl = category.ImageUrl,
                CreatedAt = category.CreatedAt,
                MenuItems = category.TblMenuItems.Select(item => new MenuItemDto
                {
                    MenuItemId = item.MenuId,
                    MenuItemName = item.Name, 
                    Price = item.Price
                }).ToList()
            };

  
            return Ok(categoryDto);
        }

        [HttpPost]
        public IActionResult CreateCategory(CategoryrequestModel categoryModel)
        {
            TblCategory category = new TblCategory
            {
                CategoryName = categoryModel.CategoryName,
                ImageUrl = categoryModel.ImageUrl,
                CreatedAt = categoryModel.CreatedAt
            };

            _db.TblCategories.Add(category);
            _db.SaveChanges();
            return StatusCode(201, new CategoryResponseModel { isSuccess = true, Message = "Category created successfully" });
        }

        [HttpPut("{id}")]
        public IActionResult UpdateCategory(int id, CategoryrequestModel categoryModel)
        {
            TblCategory category = _db.TblCategories.FirstOrDefault(c => c.CategoryId == id);
            if (category is null)
            {
                return NotFound("Category not found");
            }

            category.CategoryName = categoryModel.CategoryName;
            category.ImageUrl = categoryModel.ImageUrl;
            category.CreatedAt = categoryModel.CreatedAt;

            _db.SaveChanges();
            return Ok(new CategoryResponseModel { isSuccess = true, Message = "Category updated successfully" });
        }

        [HttpPatch("{id}")]
        public IActionResult PatchCategory(int id, CategoryPatchRequestModel requestModel)
        {
           
            var item = _db.TblCategories.FirstOrDefault(x => x.CategoryId == id);
            if (item is null)
            {
                return NotFound(new CategoryUpdateResponseModel
                {
                    IsSuccess = false,
                    Message = "Category not found"
                });
            }

            int count = 0;

           
            if (!string.IsNullOrEmpty(requestModel.CategoryName) && requestModel.CategoryName != "string")
            {
                count++;
                item.CategoryName = requestModel.CategoryName;
            }

         
            if (!string.IsNullOrEmpty(requestModel.ImageUrl) && requestModel.ImageUrl != "string")
            {
                count++;
                item.ImageUrl = requestModel.ImageUrl;
            }

      
            if (count == 0)
            {
                return BadRequest(new CategoryUpdateResponseModel
                {
                    IsSuccess = false,
                    Message = "No valid fields provided for update."
                });
            }

         
            var result = _db.SaveChanges();

         
            return Ok(new CategoryUpdateResponseModel
            {
                IsSuccess = true,
                Message = result > 0 ? "Category updated successfully" : "No changes saved",
                Data = item 
            });
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteCategory(int id)
        {
            
            TblCategory category = _db.TblCategories.FirstOrDefault(c => c.CategoryId == id);
            if (category is null)
            {
                return NotFound("Category not found");
            }

          
            bool hasLinkedItems = _db.TblMenuItems.Any(item => item.CategoryId == id);

            if (hasLinkedItems)
            {
                
                return BadRequest(new CategoryResponseModel
                {
                    isSuccess = false,
                    Message = "Cannot delete category. There are still menu items existing under this category."
                });
            }

            _db.TblCategories.Remove(category);
            _db.SaveChanges();

            return Ok(new CategoryResponseModel
            {
                isSuccess = true,
                Message = "Category deleted successfully"
            });
        }
    }
}
