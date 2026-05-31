using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Core.DTOs.Requests
{
    public class ReviewRequest
    {
        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }

        [MaxLength(500)]
        public string? Comment { get; set; }
    }
}
