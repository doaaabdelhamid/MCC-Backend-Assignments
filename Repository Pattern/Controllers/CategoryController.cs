using Microsoft.AspNetCore.Mvc;
using Repository_Pattern.Services.Category;
using Repository_Pattern.DTOs.Category;

namespace Repository_Pattern.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAll()
        => Ok(await _categoryService.GetAllAsync());
        [HttpGet("{id}")]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetById(int id)
        => Ok(await _categoryService.GetByIdAsync(id));

        [HttpPost]
        public async Task<ActionResult<CategoryDto>> create(CreateCategoryDto dto)
        {
            var category = await _categoryService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, UpdateCategoryDto dto)
        => await _categoryService.UpdateAsync(id, dto) ? NoContent() : NotFound();

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        => await _categoryService.DeleteAsync(id) ? NoContent() : NotFound();
    }
}
