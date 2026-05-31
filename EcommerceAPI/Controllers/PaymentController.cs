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
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // POST /api/payment/create-intent
        [HttpPost("create-intent")]
        public async Task<IActionResult> CreatePaymentIntent([FromBody] int orderId)
        {
            var clientSecret = await _paymentService.CreatePaymentIntentAsync(orderId, GetUserId());
            return Ok(new { clientSecret });
        }

        // POST /api/payment/confirm
        [HttpPost("confirm")]
        public async Task<IActionResult> ConfirmPayment(PaymentRequest request)
        {
            var payment = await _paymentService.ConfirmPaymentAsync(
                request.OrderId, GetUserId(), request.PaymentMethodId);
            return Ok(payment);
        }

        // GET /api/payment/{orderId}
        [HttpGet("{orderId:int}")]
        public async Task<IActionResult> GetByOrderId(int orderId)
        {
            var payment = await _paymentService.GetByOrderIdAsync(orderId, GetUserId());
            return Ok(payment);
        }
    }
}