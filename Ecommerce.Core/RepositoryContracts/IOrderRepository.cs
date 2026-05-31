using Ecommerce.Core.Helpers;
using Ecommerce.Core.Models;

namespace Ecommerce.Core.RepositoryContracts
{
    public interface IOrderRepository
    {
        public Task<PaginatedResponse<Order>> GetByUserIdAsync(int userId, int page, int pageSize);
        public Task<Order?> GetByIdAsync(int id);
        public Task AddAsync(Order order);
        public void Update(Order order);
        public Task<bool> SaveAsync();
    }
}
