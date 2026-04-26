using Ecommerce.Core.DOTs.Responses;
using Ecommerce.Core.DOTs.Requests;
using Ecommerce.Core.Helpers;
using Ecommerce.Core.Models;
using Ecommerce.Core.RepositoryContracts;
using Ecommerce.Core.ServiceContracts;

namespace Ecommerce.Core.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepo;
        private readonly JwtHelper _jwtHelper;

        public AuthService(IAuthRepository authRepo, JwtHelper jwtHelper)
        {
            _authRepo = authRepo;
            _jwtHelper = jwtHelper;
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            // Check if email already exists
            var existingUser = await _authRepo.GetByEmailAsync(request.Email);
            if (existingUser != null)
                throw new Exception("Email already registered");

            // Create new user
            var user = new ApplicationUser
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                UserName = request.Email
            };

            // Register user
            var success = await _authRepo.RegisterAsync(user, request.Password);
            if (!success)
                throw new Exception("Registration failed");

            // Create Member role if not exists
            if (!await _authRepo.RoleExistsAsync("Member"))
                await _authRepo.CreateRoleAsync("Member");

            // Add user to Member role
            await _authRepo.AddToRoleAsync(user, "Member");

            // Get roles
            var roles = await _authRepo.GetRolesAsync(user);

            // Generate token
            var token = _jwtHelper.GenerateToken(user, roles);

            return new AuthResponse
            {
                Token = token,
                Email = user.Email,
                FullName = user.FirstName + " " + user.LastName,
                Role = roles.FirstOrDefault() ?? "Member"
            };
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            // Check if user exists
            var user = await _authRepo.GetByEmailAsync(request.Email);
            if (user == null)
                throw new Exception("Invalid email or password");

            // Check password
            var validPassword = await _authRepo.CheckPasswordAsync(user, request.Password);
            if (!validPassword)
                throw new Exception("Invalid email or password");

            // Get roles
            var roles = await _authRepo.GetRolesAsync(user);

            // Generate token
            var token = _jwtHelper.GenerateToken(user, roles);

            return new AuthResponse
            {
                Token = token,
                Email = user.Email!,
                FullName = user.FirstName + " " + user.LastName,
                Role = roles.FirstOrDefault() ?? "Member"
            };
        }
    }
}
