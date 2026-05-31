using Ecommerce.Core.Models;
namespace Ecommerce.Core.RepositoryContracts
{
    public interface ICartRepository
    {
        public Task<Cart?> GetByUserIdAsync(int  userId);
        public Task AddAsync(Cart cart);
        public void Update(Cart cart);
        public Task <bool> SaveAsync();
    }
}
