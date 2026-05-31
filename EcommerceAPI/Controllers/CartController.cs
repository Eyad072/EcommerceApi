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
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET /api/cart
        [HttpGet]
        public async Task<IActionResult> GetMyCart()
        {
            var cart = await _cartService.GetMyCartAsync(GetUserId());
            return Ok(cart);
        }

        // POST /api/cart
        [HttpPost]
        public async Task<IActionResult> AddItem(CartItemRequest request)
        {
            var cart = await _cartService.AddItemAsync(GetUserId(), request);
            return Ok(cart);
        }

        // PUT /api/cart/{itemId}
        [HttpPut("{itemId:int}")]
        public async Task<IActionResult> UpdateItem(int itemId, CartItemRequest request)
        {
            var cart = await _cartService.UpdateItemAsync(GetUserId(), itemId, request);
            return Ok(cart);
        }

        // DELETE /api/cart/{itemId}
        [HttpDelete("{itemId:int}")]
        public async Task<IActionResult> RemoveItem(int itemId)
        {
            await _cartService.RemoveItemAsync(GetUserId(), itemId);
            return NoContent();
        }

        // DELETE /api/cart
        [HttpDelete]
        public async Task<IActionResult> ClearCart()
        {
            await _cartService.ClearCartAsync(GetUserId());
            return NoContent();
        }
    }
}
