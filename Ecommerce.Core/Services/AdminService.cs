using Ecommerce.Core.DTOs.Requests;
using Ecommerce.Core.DTOs.Responses;
using Ecommerce.Core.Helpers;
using Ecommerce.Core.Models;
using Ecommerce.Core.RepositoryContracts;
using Ecommerce.Core.ServiceContracts;
using Microsoft.AspNetCore.Identity;

namespace Ecommerce.Core.Services
{
    public class AdminService : IAdminService
    {
        private readonly IAdminRepository _adminRepo;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminService(
            IAdminRepository adminRepo,
            UserManager<ApplicationUser> userManager)
        {
            _adminRepo = adminRepo;
            _userManager = userManager;
        }

        public async Task<PaginatedResponse<AdminUserResponse>> GetAllUsersAsync(
            int page, int pageSize, string? status = null, string? search = null)
        {
            var result = await _adminRepo.GetAllUsersAsync(page, pageSize, status, search);

            var responses = new List<AdminUserResponse>();
            foreach (var user in result.Items)
            {
                var roles = await _userManager.GetRolesAsync(user);
                responses.Add(MapToResponse(user, roles));
            }

            return new PaginatedResponse<AdminUserResponse>
            {
                Items = responses,
                TotalCount = result.TotalCount,
                CurrentPage = result.CurrentPage,
                TotalPages = result.TotalPages,
                HasNext = result.HasNext,
                HasPrevious = result.HasPrevious
            };
        }

        public async Task<AdminUserResponse> GetUserByIdAsync(int id)
        {
            var user = await _adminRepo.GetUserByIdAsync(id);
            if (user == null)
                throw new Exception("not found");

            var roles = await _userManager.GetRolesAsync(user);
            return MapToResponse(user, roles);
        }

        public async Task ChangeUserStatusAsync(int id, string status)
        {
            var user = await _adminRepo.GetUserByIdAsync(id);
            if (user == null)
                throw new Exception("not found");

            user.status = status;
            user.UpdatedAt = DateTime.UtcNow;

            _adminRepo.UpdateUser(user);
            await _adminRepo.SaveAsync();
        }

        public async Task ChangeUserRoleAsync(int id, string role)
        {
            var user = await _adminRepo.GetUserByIdAsync(id);
            if (user == null)
                throw new Exception("not found");

            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            await _userManager.AddToRoleAsync(user, role);
        }

        public async Task DeleteUserAsync(int id)
        {
            var user = await _adminRepo.GetUserByIdAsync(id);
            if (user == null)
                throw new Exception("not found");

            _adminRepo.DeleteUser(user);
            await _adminRepo.SaveAsync();
        }

        public async Task<DashboardResponse> GetDashboardAsync()
        {
            var data = await _adminRepo.GetDashboardDataAsync();
            return new DashboardResponse
            {
                TotalUsers = data.TotalUsers,
                TotalProducts = data.TotalProducts,
                TotalOrders = data.TotalOrders,
                TotalCategories = data.TotalCategories,
                TotalRevenue = data.TotalRevenue,
                PendingOrders = data.PendingOrders,
                ProcessingOrders = data.ProcessingOrders,
                CompletedOrders = data.CompletedOrders
            };
        }

        private static AdminUserResponse MapToResponse(ApplicationUser user, IList<string> roles) => new()
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email,
            Status = user.status,
            CreatedAt = user.CreatedAt,
            Roles = roles
        };
    }
}