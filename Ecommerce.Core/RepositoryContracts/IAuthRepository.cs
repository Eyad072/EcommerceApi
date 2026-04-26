using Ecommerce.Core.Models;

namespace Ecommerce.Core.RepositoryContracts
{
    public interface IAuthRepository
    {
        public Task<ApplicationUser?> GetByEmailAsync(string email);
        public Task<bool> CheckPasswordAsync(ApplicationUser user, string password);
        public Task<bool> RegisterAsync(ApplicationUser user, string password);
        public Task<IList<string>> GetRolesAsync(ApplicationUser user);
        public Task<bool> RoleExistsAsync(string role);
        public Task CreateRoleAsync(string role);
        public Task AddToRoleAsync(ApplicationUser user, string role);
    }
}
