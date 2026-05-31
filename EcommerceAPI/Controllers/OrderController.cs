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
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET /api/order
        [HttpGet]
        public async Task<IActionResult> GetMyOrders(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var orders = await _orderService.GetMyOrdersAsync(GetUserId(), page, pageSize);
            return Ok(orders);
        }

        // GET /api/order/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await _orderService.GetByIdAsync(id, GetUserId());
            return Ok(order);
        }

        // POST /api/order
        [HttpPost]
        public async Task<IActionResult> PlaceOrder(OrderRequest request)
        {
            var order = await _orderService.PlaceOrderAsync(GetUserId(), request);
            return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
        }

        // PUT /api/order/{id}/cancel
        [HttpPut("{id:int}/cancel")]
        public async Task<IActionResult> CancelOrder(int id)
        {
            await _orderService.CancelOrderAsync(id, GetUserId());
            return NoContent();
        }

        // PUT /api/order/{id}/status
        [HttpPut("{id:int}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
        {
            await _orderService.UpdateStatusAsync(id, status);
            return NoContent();
        }
    }
}