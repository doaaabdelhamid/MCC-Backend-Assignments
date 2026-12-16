using Repository_Pattern.DTOs.Product;
using Repository_Pattern.Repository.ProductRepo;
namespace Repository_Pattern.Services.Product
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<ProductDto> CreateAsync(CreateProductDto dto)
        {
            var product = new Model.Product
            {
                Name = dto.Name,
                Price = dto.Price,
                CategoryId = dto.CategoryId
            };
            await _productRepository.AddAsync(product);

            var created = await _productRepository.GetByIdAsync(product.Id);
            return new ProductDto
            {
                Id = created!.Id,
                Name = created.Name,
                Price = created.Price,
                CategoryId = created.CategoryId,
                CategoryName = created.Category?.Name
            };
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product is null) return false;

            await _productRepository.DeleteAsync(id);
            return true;
        }
        public async Task<IEnumerable<ProductDto>> GetAllAsync()
        {
            var products = await _productRepository.GetALLAsync();
            return products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                CategoryId = p.CategoryId,
                CategoryName = p.Category?.Name
            });
        }
        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            return product is null ? null : new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                CategoryId = product.CategoryId,
                CategoryName = product.Category?.Name
            };
        }
        public async Task<bool> UpdateAsync(int id, UpdateProductDto dto)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product is null) return false;

            product.Name = dto.Name;
            product.Price = dto.Price;
            product.CategoryId = dto.CategoryId;
            product.Category = null!; 

            await _productRepository.UpdateAsync(product);
            return true;
        }
    }
}
