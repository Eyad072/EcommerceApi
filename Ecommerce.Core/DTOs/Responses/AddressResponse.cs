namespace Ecommerce.Core.DTOs.Responses
{
    public class AddressResponse
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Street { get; set; } = null!;
        public string? Apartment { get; set; }
        public string City { get; set; } = null!;
        public string State { get; set; } = null!;
        public string Country { get; set; } = null!;
        public string ZipCode { get; set; } = null!;
        public bool IsDefault { get; set; }
        public string Type { get; set; } = null!;
    }
}