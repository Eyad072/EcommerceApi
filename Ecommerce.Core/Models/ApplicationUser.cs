using Microsoft.AspNetCore.Identity;

namespace Ecommerce.Core.Models
{
    public class ApplicationUser : IdentityUser<int>
    {
        public string FirstName { get; set; } = null;
        public string LastName { get; set; } = null;

        public string? Address { get; set; }

        public DateTime CreatedAt { get; set; }= DateTime.UtcNow;

        public string status { get; set; } = "Active";

        public string? RefreshToken { get; set; }
        public string? RefreshTokenExpiration { get; set; }

        public ICollection<Address> Addresses { get; set; }= new List<Address>();
        public ICollection<Order> Orders { get; set; } = new List<Order>();

        public Cart? Cart { get; set; }


        public DateTime UpdatedAt { get; set; }
    }
}
