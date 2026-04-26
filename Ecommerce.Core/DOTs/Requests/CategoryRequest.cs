using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Core.DOTs.Requests
{
    public class CategoryRequest
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null;
        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

        public int? ParentCategoryId { get; set; }

    }
}
