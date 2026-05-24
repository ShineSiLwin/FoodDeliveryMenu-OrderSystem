using FoodDeliveryMenu_OrderSystem.Models;
using FoodDeliveryMenu_OrderSystem2.AppDbContextModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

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
            List<TblCategory> categories = _db.TblCategories.ToList();
            return Ok(categories);
        }

        [HttpGet("{id}")]
        public IActionResult GetCategory(int id)
        {
            TblCategory category = _db.TblCategories.FirstOrDefault(c => c.CategoryId == id);
            if (category is null)
            {
                return NotFound("Category not found");
            }
            return Ok(category);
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

        [HttpDelete("{id}")]
        public IActionResult DeleteCategory(int id)
        {
            TblCategory category = _db.TblCategories.FirstOrDefault(c => c.CategoryId == id);
            if (category is null)
            {
                return NotFound("Category not found");
            }

            _db.TblCategories.Remove(category);
            _db.SaveChanges();
            return Ok(new CategoryResponseModel { isSuccess = true, Message = "Category deleted successfully" });
        }
    }
}
