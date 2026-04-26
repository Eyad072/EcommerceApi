

namespace Ecommerce.Core.Models
{
    public class Address :BaseEntity
    {
        public int UserId { get; set; }

        public ApplicationUser User { get; set; }

        public string FullName { get; set; }=string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;
        public string? Apartment { get; set; }
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string ZibCode { get; set; } = string.Empty;
        public bool IsDefualt { get; set; }=false;
        public string Type { get; set; } = "Home";

    }
}
