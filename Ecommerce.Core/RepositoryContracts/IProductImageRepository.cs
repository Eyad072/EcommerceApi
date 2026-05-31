using Ecommerce.Core.Models;

namespace Ecommerce.Core.RepositoryContracts
{
    public interface IProductImageRepository
    {
        public Task<ProductImage?> GetByIdAsync(int id);
        public Task AddAsync(ProductImage image);
        public void Update(ProductImage image);
        public void Delete(ProductImage image);
        public Task<bool> SaveAsync();
    }
}