using Microsoft.AspNetCore.Http;

namespace ProductAPI.Core.DTOs
{
    public record CreateProductDTO(
        string ProductName,
        string ProductDescription,
        string BrandName,
        string CategoryName,
        IFormFile UploadImage,
        decimal Price,
        int Quantity);
}
