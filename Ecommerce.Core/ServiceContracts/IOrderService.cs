using Ecommerce.Core.DTOs.Requests;
using Ecommerce.Core.DTOs.Responses;
using Ecommerce.Core.Helpers;

namespace Ecommerce.Core.ServiceContracts
{
    public interface IOrderService
    {
        public Task<PaginatedResponse<OrderResponse>> GetMyOrdersAsync(int userId, int page, int pageSize);
        public Task<OrderResponse> GetByIdAsync(int id, int userId);
        public Task<OrderResponse> PlaceOrderAsync(int userId, OrderRequest request);
        public Task CancelOrderAsync(int id, int userId);
        public Task UpdateStatusAsync(int id, string status);
    }
}
