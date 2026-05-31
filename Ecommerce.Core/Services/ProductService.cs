using Ecommerce.Core.DOTs.Requests;
using Ecommerce.Core.DTOs.Responses;
using Ecommerce.Core.Helpers;
using Ecommerce.Core.Models;
using Ecommerce.Core.RepositoryContracts;
using Ecommerce.Core.ServiceContracts;

namespace Ecommerce.Core.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepo;

        public ProductService(IProductRepository productRepo)
        {
            _productRepo = productRepo;
        }

        public async Task<PaginatedResponse<ProductResponse>> GetAllAsync(
            int page, int pageSize,
            int? categoryId = null,
            string? search = null,
            decimal? minPrice = null,
            decimal? maxPrice = null)
        {
            var result = await _productRepo.GetAllAsync(page, pageSize, categoryId, search, minPrice, maxPrice);

            return new PaginatedResponse<ProductResponse>
            {
                Items = result.Items.Select(MapToResponse).ToList(),
                TotalCount = result.TotalCount,
                TotalPages = result.TotalPages,
                CurrentPage = result.CurrentPage,
                HasNext = result.HasNext,
                HasPrevious = result.HasPrevious
            };
        }
        public async Task<ProductResponse> GetByIdAsync(int id)
        {
            var product =await _productRepo.GetByIdAsync(id);
            if (product == null)
                throw new Exception("NotFound");

            return MapToResponse(product);

        }
        public async Task<ProductResponse> AddAsync(ProductRequest request)
        {
            var product = new Product
            {
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                CategoryId = request.CategoryId,
                DiscountPrice = request.DiscountPrice,
                Stock = request.Stock,
                Brand = request.Brand,
            };
            await _productRepo.AddAsync(product);
            await _productRepo.SaveAsync();
            return MapToResponse(product);
        }
        public async Task UpdateAsync(int id, ProductRequest request)
        {
            var product = await _productRepo.GetByIdAsync(id);
            if (product == null)
                throw new Exception("NotFound");

           product.Name = request.Name;
           product.Description = request.Description;
           product.Price = request.Price;
           product.CategoryId = request.CategoryId;
           product.DiscountPrice = request.DiscountPrice;
           product.Stock = request.Stock;
           product.Brand = request.Brand;

            _productRepo.Update(product);
            await _productRepo.SaveAsync();

        }
        public async Task DeleteAsync(int id)
        {
            var product = await _productRepo.GetByIdAsync(id);
            if (product == null)
                throw new Exception("NotFound");

            _productRepo.Delete(product);
            await _productRepo.SaveAsync();

        }

        private static ProductResponse MapToResponse(Product product) => new()
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            DiscountPrice = product.DiscountPrice,
            Stock = product.Stock,
            Brand = product.Brand,
            IsActive = product.IsActive,
            CategoryId = product.CategoryId,
            CategoryName = product.Category?.Name ?? string.Empty,
            Images = product.productImages.Select(i => i.ImageUrl).ToList(),
            AverageRating = product.Reviews.Any()
                  ? product.Reviews.Average(r => r.Rating)
                  : 0
        };
    }
}
