using Ecommerce.Core.DTOs.Requests;
using Ecommerce.Core.DTOs.Responses;
using Ecommerce.Core.Helpers;
using Ecommerce.Core.Models;
using Ecommerce.Core.RepositoryContracts;
using Ecommerce.Core.ServiceContracts;

namespace Ecommerce.Core.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviewRepo;

        public ReviewService(IReviewRepository reviewRepo)
        {
            _reviewRepo = reviewRepo;
        }

        public async Task<PaginatedResponse<ReviewResponse>> GetByProductIdAsync(
            int productId, int page, int pageSize)
        {
            var result = await _reviewRepo.GetByProductIdAsync(productId, page, pageSize);

            return new PaginatedResponse<ReviewResponse>
            {
                Items = result.Items.Select(MapToResponse).ToList(),
                TotalCount = result.TotalCount,
                CurrentPage = result.CurrentPage,
                TotalPages = result.TotalPages,
                HasNext = result.HasNext,
                HasPrevious = result.HasPrevious
            };
        }

        public async Task<ReviewResponse> AddAsync(int userId, int productId, ReviewRequest request)
        {
            // Check user ordered the product
            var hasOrdered = await _reviewRepo.HasUserOrderedProductAsync(userId, productId);
            if (!hasOrdered)
                throw new Exception("invalid you must purchase the product before reviewing");

            // Check duplicate
            var existing = await _reviewRepo.GetByUserAndProductAsync(userId, productId);
            if (existing != null)
                throw new Exception("already reviewed this product");

            var review = new Review
            {
                UserId = userId,
                ProductId = productId,
                Rating = request.Rating,
                Comment = request.Comment
            };

            await _reviewRepo.AddAsync(review);
            await _reviewRepo.SaveAsync();

            return MapToResponse(review);
        }

        public async Task DeleteAsync(int id, int userId, bool isAdmin)
        {
            var review = await _reviewRepo.GetByIdAsync(id);
            if (review == null)
                throw new Exception("not found");

            if (!isAdmin && review.UserId != userId)
                throw new Exception("forbidden");

            _reviewRepo.Delete(review);
            await _reviewRepo.SaveAsync();
        }

        private static ReviewResponse MapToResponse(Review review) => new()
        {
            Id = review.Id,
            ProductId = review.ProductId,
            UserId = review.UserId,
            UserName = review.User?.UserName ?? string.Empty,
            Rating = review.Rating,
            Comment = review.Comment,
            CreatedAt = review.CreatedAt
        };
    }
}