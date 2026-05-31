using Ecommerce.Core.DTOs.Requests;
using Ecommerce.Core.ServiceContracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EcommerceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AddressController : ControllerBase
    {
        private readonly IAddressService _addressService;

        public AddressController(IAddressService addressService)
        {
            _addressService = addressService;
        }

        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET /api/address
        [HttpGet]
        public async Task<IActionResult> GetMyAddresses()
        {
            var addresses = await _addressService.GetMyAddressesAsync(GetUserId());
            return Ok(addresses);
        }

        // GET /api/address/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var address = await _addressService.GetByIdAsync(id, GetUserId());
            return Ok(address);
        }

        // POST /api/address
        [HttpPost]
        public async Task<IActionResult> Add(AddressRequest request)
        {
            var address = await _addressService.AddAsync(GetUserId(), request);
            return CreatedAtAction(nameof(GetById), new { id = address.Id }, address);
        }

        // PUT /api/address/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, AddressRequest request)
        {
            await _addressService.UpdateAsync(id, GetUserId(), request);
            return NoContent();
        }

        // DELETE /api/address/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _addressService.DeleteAsync(id, GetUserId());
            return NoContent();
        }

        // PUT /api/address/{id}/set-default
        [HttpPut("{id:int}/set-default")]
        public async Task<IActionResult> SetDefault(int id)
        {
            await _addressService.SetDefaultAsync(id, GetUserId());
            return NoContent();
        }
    }
}
