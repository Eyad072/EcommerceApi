using Ecommerce.Core.DTOs.Requests;
using Ecommerce.Core.DTOs.Responses;

namespace Ecommerce.Core.ServiceContracts
{
    public interface ICartService
    {
        public Task<CartResponse> GetMyCartAsync(int userId);
        public Task<CartResponse> AddItemAsync(int userId, CartItemRequest request);
        public Task<CartResponse> UpdateItemAsync(int userId, int itemId, CartItemRequest request);
        public Task RemoveItemAsync(int userId, int itemId);
        public Task ClearCartAsync(int userId);
    }
}
