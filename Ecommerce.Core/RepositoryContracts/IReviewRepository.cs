using Ecommerce.Core.Helpers;
using Ecommerce.Core.Models;

namespace Ecommerce.Core.RepositoryContracts
{
    public interface IReviewRepository
    {
        public Task<PaginatedResponse<Review>> GetByProductIdAsync(int productId, int page, int pageSize);
        public Task<Review?> GetByIdAsync(int id);
        public Task<Review?> GetByUserAndProductAsync(int userId, int productId);
        public Task<bool> HasUserOrderedProductAsync(int userId, int productId);
        public Task AddAsync(Review review);
        public void Delete(Review review);
        public Task<bool> SaveAsync();
    }
}