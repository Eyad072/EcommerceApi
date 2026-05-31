using Ecommerce.Core.Helpers;
using Ecommerce.Core.Models;

namespace Ecommerce.Core.RepositoryContracts
{
    public interface IAdminRepository
    {
        public Task<PaginatedResponse<ApplicationUser>> GetAllUsersAsync(
            int page, int pageSize, string? status = null, string? search = null);
        public Task<ApplicationUser?> GetUserByIdAsync(int id);
        public void UpdateUser(ApplicationUser user);
        public void DeleteUser(ApplicationUser user);
        public Task<DashboardData> GetDashboardDataAsync();
        public Task<bool> SaveAsync();
    }

    public class DashboardData
    {
        public int TotalUsers { get; set; }
        public int TotalProducts { get; set; }
        public int TotalOrders { get; set; }
        public int TotalCategories { get; set; }
        public decimal TotalRevenue { get; set; }
        public int PendingOrders { get; set; }
        public int ProcessingOrders { get; set; }
        public int CompletedOrders { get; set; }
    }
}
