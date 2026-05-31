using Ecommerce.Core.DTOs.Requests;
using Ecommerce.Core.DTOs.Responses;

namespace Ecommerce.Core.ServiceContracts
{
    public interface IAddressService
    {
        public Task<List<AddressResponse>> GetMyAddressesAsync(int userId);
        public Task<AddressResponse> GetByIdAsync(int id, int userId);
        public Task<AddressResponse> AddAsync(int userId, AddressRequest request);
        public Task UpdateAsync(int id, int userId, AddressRequest request);
        public Task DeleteAsync(int id, int userId);
        public Task SetDefaultAsync(int id, int userId);
    }
}