using Ecommerce.Core.DTOs.Requests;
using Ecommerce.Core.ServiceContracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceAPI.Controllers
{
    [ApiController]
    [Route("api/admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        // GET /api/admin/users
        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? status = null,
            [FromQuery] string? search = null)
        {
            var users = await _adminService.GetAllUsersAsync(page, pageSize, status, search);
            return Ok(users);
        }

        // GET /api/admin/users/{id}
        [HttpGet("users/{id:int}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _adminService.GetUserByIdAsync(id);
            return Ok(user);
        }

        // PUT /api/admin/users/{id}/status
        [HttpPut("users/{id:int}/status")]
        public async Task<IActionResult> ChangeStatus(int id, ChangeStatusRequest request)
        {
            await _adminService.ChangeUserStatusAsync(id, request.Status);
            return NoContent();
        }

        // PUT /api/admin/users/{id}/role
        [HttpPut("users/{id:int}/role")]
        public async Task<IActionResult> ChangeRole(int id, ChangeRoleRequest request)
        {
            await _adminService.ChangeUserRoleAsync(id, request.Role);
            return NoContent();
        }

        // DELETE /api/admin/users/{id}
        [HttpDelete("users/{id:int}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            await _adminService.DeleteUserAsync(id);
            return NoContent();
        }

        // GET /api/admin/dashboard
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var dashboard = await _adminService.GetDashboardAsync();
            return Ok(dashboard);
        }
    }
}
