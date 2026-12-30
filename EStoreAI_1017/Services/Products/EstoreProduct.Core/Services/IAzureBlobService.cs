using Microsoft.AspNetCore.Http;

namespace ProductAPI.Core.Services
{
    public interface IAzureBlobService
    {
        Task<(string imageUrl, string imageName)>
            UploadImageAsync(IFormFile file);
        Task DeleteImageAsync(string imageName);
    }
}
