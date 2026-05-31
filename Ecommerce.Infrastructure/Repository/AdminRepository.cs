using Ecommerce.Core.Helpers;
using Ecommerce.Core.Models;
using Ecommerce.Core.RepositoryContracts;
using Ecommerce.Infrastructure.DbContext;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Repository
{
    public class AdminRepository : IAdminRepository
    {
        private readonly AppDbContext _context;

        public AdminRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PaginatedResponse<ApplicationUser>> GetAllUsersAsync(
            int page, int pageSize, string? status = null, string? search = null)
        {
            var query = _context.Users.AsQueryable();

            if (!string.IsNullOrEmpty(status))
                query = query.Where(u => u.status == status);

            if (!string.IsNullOrEmpty(search))
                query = query.Where(u =>
                    (u.UserName != null && u.UserName.Contains(search)) ||
                    (u.Email != null && u.Email.Contains(search)));

            query = query.OrderByDescending(u => u.CreatedAt);

            return PaginationHelper.Paginate(query, page, pageSize);
        }

        public async Task<ApplicationUser?> GetUserByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public void UpdateUser(ApplicationUser user)
        {
            _context.Users.Update(user);
        }

        public void DeleteUser(ApplicationUser user)
        {
            _context.Users.Remove(user);
        }

        public async Task<DashboardData> GetDashboardDataAsync()
        {
            return new DashboardData
            {
                TotalUsers = await _context.Users.CountAsync(),
                TotalProducts = await _context.Products.CountAsync(),
                TotalOrders = await _context.Orders.CountAsync(),
                TotalCategories = await _context.Categories.CountAsync(),
                TotalRevenue = await _context.Payments
                    .Where(p => p.Status == "Paid")
                    .SumAsync(p => p.Amount),
                PendingOrders = await _context.Orders
                    .CountAsync(o => o.Status == "Pending"),
                ProcessingOrders = await _context.Orders
                    .CountAsync(o => o.Status == "Processing"),
                CompletedOrders = await _context.Orders
                    .CountAsync(o => o.Status == "Completed")
            };
        }

        public async Task<bool> SaveAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}