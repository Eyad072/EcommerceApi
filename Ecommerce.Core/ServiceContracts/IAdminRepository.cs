using Ecommerce.Core.DTOs.Requests;
using Ecommerce.Core.DTOs.Responses;
using Ecommerce.Core.Helpers;

namespace Ecommerce.Core.ServiceContracts
{
    public interface IAdminService
    {
        public Task<PaginatedResponse<AdminUserResponse>> GetAllUsersAsync(
            int page, int pageSize, string? status = null, string? search = null);
        public Task<AdminUserResponse> GetUserByIdAsync(int id);
        public Task ChangeUserStatusAsync(int id, string status);
        public Task ChangeUserRoleAsync(int id, string role);
        public Task DeleteUserAsync(int id);
        public Task<DashboardResponse> GetDashboardAsync();
    }
}