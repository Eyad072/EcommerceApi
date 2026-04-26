using Ecommerce.Core.DOTs.Requests;
using Ecommerce.Core.DOTs.Responses;
using Ecommerce.Core.Models;
using Ecommerce.Core.RepositoryContracts;
using Ecommerce.Core.ServiceContracts;

namespace Ecommerce.Core.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepo;

        public CategoryService(ICategoryRepository categoryRepo)
        {
            _categoryRepo = categoryRepo;
        }

        public async Task<List<CategoryResponse>> GetAllAsync()
        {
            var categories = await _categoryRepo.GetAllAsync();
            return categories.Select(MapToResponse).ToList();
        }

        public async Task<CategoryResponse> GetByIdAsync(int id)
        {
            var category = await _categoryRepo.GetByIdAsync(id);
            if (category == null)
                throw new Exception("not found");

            return MapToResponse(category);
        }

        public async Task<CategoryResponse> AddAsync(CategoryRequest request)
        {
            var category = new Category
            {
                Name = request.Name,
                Description = request.Description,
                ImageUrl = request.ImageUrl,
                ParentCategoryId = request.ParentCategoryId
            };

            await _categoryRepo.AddAsync(category);
            await _categoryRepo.SaveAsync();

            return MapToResponse(category);
        }

        public async Task UpdateAsync(int id, CategoryRequest request)
        {
            var category = await _categoryRepo.GetByIdAsync(id);
            if (category == null)
                throw new Exception("not found");

            category.Name = request.Name;
            category.Description = request.Description;
            category.ImageUrl = request.ImageUrl;
            category.ParentCategoryId = request.ParentCategoryId;
            category.UpdatedAt = DateTime.UtcNow;

            _categoryRepo.Update(category);
            await _categoryRepo.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var category = await _categoryRepo.GetByIdAsync(id);
            if (category == null)
                throw new Exception("not found");

            _categoryRepo.Delete(category);
            await _categoryRepo.SaveAsync();
        }

        private static CategoryResponse MapToResponse(Category category) => new()
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            ImageUrl = category.ImageUrl,
            ParentCategoryId = category.ParentCategoryId,
            SubCategories = category.Subcategories
                .Select(MapToResponse).ToList()
        };
    }
}
