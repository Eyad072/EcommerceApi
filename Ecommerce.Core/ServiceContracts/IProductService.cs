using Ecommerce.Core.DOTs.Requests;
using Ecommerce.Core.DTOs.Responses;
using Ecommerce.Core.Helpers;

namespace Ecommerce.Core.ServiceContracts
{
    public interface IProductService
    {
        public Task<PaginatedResponse<ProductResponse>> GetAllAsync(
            int page, int pageSize,
            int? categoryId = null,
            string? search = null,
            decimal? minPrice = null,
            decimal? maxPrice = null);
        public Task<ProductResponse> GetByIdAsync(int id);
        public Task<ProductResponse> AddAsync(ProductRequest request);
        public Task UpdateAsync(int id, ProductRequest request);
        public Task DeleteAsync(int id);
    }
}
