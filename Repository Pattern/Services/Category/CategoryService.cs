using Repository_Pattern.DTOs.Category;
using Repository_Pattern.Repository.CategoryRepo;

namespace Repository_Pattern.Services.Category
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto)
        {
            var category = new Model.Category
            {
                Name = dto.Name,
            };
            await _categoryRepository.AddAsync(category);
            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name
            };
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category is null) return false;

            await _categoryRepository.DeleteAsync(id);
            return true;
        }
        public async Task<IEnumerable<CategoryDto>> GetAllAsync()
        {
            var category = await _categoryRepository.GetALLAsync();
            return category.Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name
            });
        }
        public async Task<CategoryDto> GetByIdAsync(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            return category is null ? null! : new CategoryDto
            {
                Id = category.Id,
                Name = category.Name
            };
        }
        public async Task<bool> UpdateAsync(int id, UpdateCategoryDto dto)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category is null) return false;

            category.Name = dto.Name;
            await _categoryRepository.UpdateAsync(category);
            return true;
        }
    }
}
