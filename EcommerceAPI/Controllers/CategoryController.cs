using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Ecommerce.Core.DOTs.Requests;
using Ecommerce.Core.ServiceContracts;

namespace EcommerceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var Categories=await _categoryService.GetAllAsync();
            return Ok(Categories);
        }

        [HttpGet("{id:int}")]

        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var Category = await _categoryService.GetByIdAsync(id);
                return Ok(Category);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);

            }
        }

        [HttpPost]
        [Authorize (Roles ="Admin")]
        public async Task <IActionResult> Add(CategoryRequest request)
        {
            var Category=await _categoryService.AddAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = Category.Id }, Category);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Update(int id,CategoryRequest request)
        {
            try
            {
                await _categoryService.UpdateAsync(id, request);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);

            }

        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id, CategoryRequest request)
        {
            try
            {
                await _categoryService.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);

            }

        }


    }
}
