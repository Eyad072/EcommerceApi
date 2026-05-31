using Ecommerce.Core.DTOs.Requests;
using Ecommerce.Core.ServiceContracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EcommerceAPI.Controllers
{
    [ApiController]
    [Route("api")]
    public class ReviewController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        private bool IsAdmin() => User.IsInRole("Admin");

        // GET /api/product/{id}/reviews
        [HttpGet("product/{id:int}/reviews")]
        public async Task<IActionResult> GetByProduct(
            int id,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var reviews = await _reviewService.GetByProductIdAsync(id, page, pageSize);
            return Ok(reviews);
        }

        // POST /api/product/{id}/reviews
        [HttpPost("product/{id:int}/reviews")]
        [Authorize]
        public async Task<IActionResult> Add(int id, ReviewRequest request)
        {
            var review = await _reviewService.AddAsync(GetUserId(), id, request);
            return StatusCode(201, review);
        }

        // DELETE /api/review/{id}
        [HttpDelete("review/{id:int}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            await _reviewService.DeleteAsync(id, GetUserId(), IsAdmin());
            return NoContent();
        }

        // DELETE /api/admin/review/{id}
        [HttpDelete("admin/review/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminDelete(int id)
        {
            await _reviewService.DeleteAsync(id, GetUserId(), true);
            return NoContent();
        }
    }
}