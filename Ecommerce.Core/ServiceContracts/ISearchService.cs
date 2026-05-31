using Ecommerce.Core.DTOs.Responses;
using Ecommerce.Core.Helpers;

namespace Ecommerce.Core.ServiceContracts
{
    public interface ISearchService
    {
        public Task<PaginatedResponse<ProductResponse>> SearchAsync(
            string keyword, int page, int pageSize);
    }
}