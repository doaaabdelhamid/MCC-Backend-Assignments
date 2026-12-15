using Repository_Pattern.Model;
namespace Repository_Pattern.Repository.ProductRepo
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetALLAsync();
        Task<Product?> GetByIdAsync(int id);
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);
    }
}
