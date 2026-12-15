using Repository_Pattern.Model;
namespace Repository_Pattern.Repository.CategoryRepo
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetALLAsync();
        Task<Category?> GetByIdAsync(int id);
        Task AddAsync(Category category);
        Task UpdateAsync(Category category);
        Task DeleteAsync(int id);
    }
}
