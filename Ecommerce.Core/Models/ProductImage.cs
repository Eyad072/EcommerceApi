using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Core.Models
{
    public class ProductImage :BaseEntity
    {
        public string ImageUrl { get; set; } = null;
        public bool IsMain { get; set; }=false;

        public int ProductId { get; set; }

        public Product Product { get; set; }
    }
}
