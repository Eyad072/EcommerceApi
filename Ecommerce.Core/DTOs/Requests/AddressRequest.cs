using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Core.DTOs.Requests
{
    public class AddressRequest
    {
        [Required]
        public string FullName { get; set; } = null!;

        [Required]
        public string PhoneNumber { get; set; } = null!;

        [Required]
        public string Street { get; set; } = null!;

        public string? Apartment { get; set; }

        [Required]
        public string City { get; set; } = null!;

        [Required]
        public string State { get; set; } = null!;

        [Required]
        public string Country { get; set; } = null!;

        [Required]
        public string ZipCode { get; set; } = null!;

        public bool IsDefault { get; set; } = false;
        public string Type { get; set; } = "Home";
    }
}