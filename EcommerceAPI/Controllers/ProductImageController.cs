using Ecommerce.Core.Models;
using Ecommerce.Core.RepositoryContracts;
using Ecommerce.Core.ServiceContracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceAPI.Controllers
{
    [ApiController]
    [Route("api/product/{productId:int}/images")]
    [Authorize(Roles = "Admin")]
    public class ProductImageController : ControllerBase
    {
        private readonly IProductImageRepository _imageRepo;
        private readonly IProductRepository _productRepo;
        private readonly IFileService _fileService;

        public ProductImageController(
            IProductImageRepository imageRepo,
            IProductRepository productRepo,
            IFileService fileService)
        {
            _imageRepo = imageRepo;
            _productRepo = productRepo;
            _fileService = fileService;
        }

        // POST /api/product/{productId}/images
        [HttpPost]
        public async Task<IActionResult> Upload(int productId, IFormFile file)
        {
            var product = await _productRepo.GetByIdAsync(productId);
            if (product == null)
                return NotFound("product not found");

            var imageUrl = await _fileService.UploadImageAsync(file, "products");

            var image = new ProductImage
            {
                ProductId = productId,
                ImageUrl = imageUrl,
                IsMain = !product.productImages.Any()
            };

            await _imageRepo.AddAsync(image);
            await _imageRepo.SaveAsync();

            return StatusCode(201, new { imageUrl });
        }

        // PUT /api/product/{productId}/images/{imageId}/main
        [HttpPut("{imageId:int}/main")]
        public async Task<IActionResult> SetMain(int productId, int imageId)
        {
            var product = await _productRepo.GetByIdAsync(productId);
            if (product == null)
                return NotFound("product not found");

            foreach (var img in product.productImages)
            {
                img.IsMain = img.Id == imageId;
                _imageRepo.Update(img);
            }

            await _imageRepo.SaveAsync();
            return NoContent();
        }

        // DELETE /api/product/{productId}/images/{imageId}
        [HttpDelete("{imageId:int}")]
        public async Task<IActionResult> Delete(int imageId)
        {
            var image = await _imageRepo.GetByIdAsync(imageId);
            if (image == null)
                return NotFound("image not found");

            _fileService.DeleteImage(image.ImageUrl);
            _imageRepo.Delete(image);
            await _imageRepo.SaveAsync();

            return NoContent();
        }
    }
}