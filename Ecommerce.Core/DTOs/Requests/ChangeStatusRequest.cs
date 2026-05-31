using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Core.DTOs.Requests
{
    public class ChangeStatusRequest
    {
        [Required]
        public string Status { get; set; } = null!;
    }

    public class ChangeRoleRequest
    {
        [Required]
        public string Role { get; set; } = null!;
    }
}