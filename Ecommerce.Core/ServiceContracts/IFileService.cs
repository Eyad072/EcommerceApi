using Microsoft.AspNetCore.Http;

namespace Ecommerce.Core.ServiceContracts
{
    public interface IFileService
    {
        public Task<string> UploadImageAsync(IFormFile file, string folder);
        public void DeleteImage(string imageUrl);
    }
}