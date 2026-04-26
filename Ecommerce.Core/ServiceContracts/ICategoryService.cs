using Ecommerce.Core.DOTs.Requests;
using Ecommerce.Core.DOTs.Responses;

namespace Ecommerce.Core.ServiceContracts
{
    public interface ICategoryService
    {
        public Task<List<CategoryResponse>> GetAllAsync();
        public Task<CategoryResponse> GetByIdAsync(int id);
        public Task<CategoryResponse> AddAsync(CategoryRequest request);
        public Task UpdateAsync(int id,CategoryRequest request);
        public Task DeleteAsync(int id);

    }
}
