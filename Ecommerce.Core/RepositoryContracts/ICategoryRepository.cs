using Ecommerce.Core.Models;
namespace Ecommerce.Core.RepositoryContracts
{
    public interface ICategoryRepository
    {
        public Task<List<Category>> GetAllAsync();
        public Task<Category?> GetByIdAsync(int id);

        public Task AddAsync(Category category);
        public void Update(Category category);
        public void Delete(Category category);

        public Task<bool> SaveAsync();

    }
}
