using Ecommerce.Core.DOTs.Requests;
using Ecommerce.Core.DOTs.Responses;

namespace Ecommerce.Core.ServiceContracts
{
    public interface IAuthService
    {
        public Task <AuthResponse> RegisterAsync(RegisterRequest request);
        public Task<AuthResponse> LoginAsync(LoginRequest request);

    }
}
