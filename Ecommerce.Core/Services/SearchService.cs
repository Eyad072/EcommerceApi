using Ecommerce.Core.DTOs.Responses;
using Ecommerce.Core.Helpers;
using Ecommerce.Core.RepositoryContracts;
using Ecommerce.Core.ServiceContracts;

namespace Ecommerce.Core.Services
{
    public class SearchService : ISearchService
    {
        private readonly IProductRepository _productRepo;

        public SearchService(IProductRepository productRepo)
        {
            _productRepo = productRepo;
        }

        public async Task<PaginatedResponse<ProductResponse>> SearchAsync(
            string keyword, int page, int pageSize)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                throw new Exception("invalid keyword is required");

            var result = await _productRepo.GetAllAsync(
                page, pageSize, search: keyword);

            return new PaginatedResponse<ProductResponse>
            {
                Items = result.Items.Select(p => new ProductResponse
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    DiscountPrice = p.DiscountPrice,
                    Stock = p.Stock,
                    Brand = p.Brand,
                    IsActive = p.IsActive,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category?.Name ?? string.Empty,
                    Images = p.productImages.Select(i => i.ImageUrl).ToList(),
                    AverageRating = p.Reviews.Any()
                        ? p.Reviews.Average(r => r.Rating) : 0
                }).ToList(),
                TotalCount = result.TotalCount,
                CurrentPage = result.CurrentPage,
                TotalPages = result.TotalPages,
                HasNext = result.HasNext,
                HasPrevious = result.HasPrevious
            };
        }
    }
}