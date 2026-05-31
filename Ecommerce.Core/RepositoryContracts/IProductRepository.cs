using Ecommerce.Core.Helpers;
using Ecommerce.Core.Models;

namespace Ecommerce.Core.RepositoryContracts
{
    public interface IProductRepository
    {
        public Task<PaginatedResponse<Product>> GetAllAsync(
            int page, int pageSize,
            int? categoryId = null,
            string? search = null,
            decimal? minPrice = null,
            decimal? maxPrice = null);
        public Task<Product?> GetByIdAsync(int id);
        public Task AddAsync(Product product);
        public void Update(Product product);
        public void Delete(Product product);
        public Task<bool> SaveAsync();
    }
}