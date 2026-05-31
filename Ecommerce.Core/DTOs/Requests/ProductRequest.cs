using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Core.DOTs.Requests
{
    public class ProductRequest
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null;

        public string? Description { get; set; } 

        [Required]
        [Range(.01, double.MaxValue)]
        public decimal Price { get; set; }

        public decimal? DiscountPrice { get; set; }

        [Required]
        [Range(0,int.MaxValue)]
        public int Stock {  get; set; }

        public string? Brand { get; set; }

        [Required]
        public int CategoryId { get; set; }

    }
}
