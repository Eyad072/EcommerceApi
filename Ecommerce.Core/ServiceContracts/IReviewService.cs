using Ecommerce.Core.DTOs.Requests;
using Ecommerce.Core.DTOs.Responses;
using Ecommerce.Core.Helpers;

namespace Ecommerce.Core.ServiceContracts
{
    public interface IReviewService
    {
        public Task<PaginatedResponse<ReviewResponse>> GetByProductIdAsync(int productId, int page, int pageSize);
        public Task<ReviewResponse> AddAsync(int userId, int productId, ReviewRequest request);
        public Task DeleteAsync(int id, int userId, bool isAdmin);
    }
}