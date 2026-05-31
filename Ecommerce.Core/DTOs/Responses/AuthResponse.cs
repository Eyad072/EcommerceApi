using System.ComponentModel.DataAnnotations;


namespace Ecommerce.Core.DOTs.Responses
{
    public class AuthResponse
    {
        public string Token { get; set; } = null;
        public string RefreshToken { get; set; } = null;
        public string Email { get; set; } = null;
        public string FullName { get; set; } = null;
        public string Role { get; set; } = null;

    }
}
