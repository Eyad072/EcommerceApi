using Ecommerce.Core.DTOs.Requests;
using Ecommerce.Core.DTOs.Responses;
using Ecommerce.Core.Models;
using Ecommerce.Core.RepositoryContracts;
using Ecommerce.Core.ServiceContracts;

namespace Ecommerce.Core.Services
{
    public class AddressService : IAddressService
    {
        private readonly IAddressRepository _addressRepo;

        public AddressService(IAddressRepository addressRepo)
        {
            _addressRepo = addressRepo;
        }

        public async Task<List<AddressResponse>> GetMyAddressesAsync(int userId)
        {
            var addresses = await _addressRepo.GetByUserIdAsync(userId);
            return addresses.Select(MapToResponse).ToList();
        }

        public async Task<AddressResponse> GetByIdAsync(int id, int userId)
        {
            var address = await _addressRepo.GetByIdAsync(id);
            if (address == null)
                throw new Exception("not found");

            if (address.UserId != userId)
                throw new Exception("forbidden");

            return MapToResponse(address);
        }

        public async Task<AddressResponse> AddAsync(int userId, AddressRequest request)
        {
            var addresses = await _addressRepo.GetByUserIdAsync(userId);

          
            bool isDefault = !addresses.Any() || request.IsDefault;

           
            if (isDefault)
            {
                foreach (var addr in addresses.Where(a => a.IsDefualt))
                {
                    addr.IsDefualt = false;
                    _addressRepo.Update(addr);
                }
            }

            var address = new Address
            {
                UserId = userId,
                FullName = request.FullName,
                PhoneNumber = request.PhoneNumber,
                Street = request.Street,
                Apartment = request.Apartment,
                City = request.City,
                State = request.State,
                Country = request.Country,
                ZibCode = request.ZipCode,
                IsDefualt = isDefault,
                Type = request.Type
            };

            await _addressRepo.AddAsync(address);
            await _addressRepo.SaveAsync();

            return MapToResponse(address);
        }

        public async Task UpdateAsync(int id, int userId, AddressRequest request)
        {
            var address = await _addressRepo.GetByIdAsync(id);
            if (address == null)
                throw new Exception("not found");

            if (address.UserId != userId)
                throw new Exception("forbidden");

            address.FullName = request.FullName;
            address.PhoneNumber = request.PhoneNumber;
            address.Street = request.Street;
            address.Apartment = request.Apartment;
            address.City = request.City;
            address.State = request.State;
            address.Country = request.Country;
            address.ZibCode = request.ZipCode;
            address.Type = request.Type;
            address.UpdatedAt = DateTime.UtcNow;

            _addressRepo.Update(address);
            await _addressRepo.SaveAsync();
        }

        public async Task DeleteAsync(int id, int userId)
        {
            var address = await _addressRepo.GetByIdAsync(id);
            if (address == null)
                throw new Exception("not found");

            if (address.UserId != userId)
                throw new Exception("forbidden");

            _addressRepo.Delete(address);
            await _addressRepo.SaveAsync();
        }

        public async Task SetDefaultAsync(int id, int userId)
        {
            var addresses = await _addressRepo.GetByUserIdAsync(userId);

            var address = addresses.FirstOrDefault(a => a.Id == id);
            if (address == null)
                throw new Exception("not found");

            foreach (var addr in addresses)
            {
                addr.IsDefualt = addr.Id == id;
                _addressRepo.Update(addr);
            }

            await _addressRepo.SaveAsync();
        }

        private static AddressResponse MapToResponse(Address address) => new()
        {
            Id = address.Id,
            FullName = address.FullName,
            PhoneNumber = address.PhoneNumber,
            Street = address.Street,
            Apartment = address.Apartment,
            City = address.City,
            State = address.State,
            Country = address.Country,
            ZipCode = address.ZibCode,
            IsDefault = address.IsDefualt,
            Type = address.Type
        };
    }
}
