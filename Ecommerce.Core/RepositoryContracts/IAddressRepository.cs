using Ecommerce.Core.Models;

namespace Ecommerce.Core.RepositoryContracts
{
    public interface IAddressRepository
    {
        public Task<List<Address>> GetByUserIdAsync(int userId);
        public Task<Address?> GetByIdAsync(int id);
        public Task AddAsync(Address address);
        public void Update(Address address);
        public void Delete(Address address);
        public Task<bool> SaveAsync();
    }
}