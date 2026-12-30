using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using ProductAPI.Core.Services;

namespace ProductAPI.Application.Services
{
    public class AzureBlobService : IAzureBlobService
    {
        private readonly BlobContainerClient _containerClient;

        public AzureBlobService(IConfiguration configuration)
        {
            var connectionstring = configuration["AzureClients:ConnectionString"];
            var containerName = configuration["AzureClients:ContainerName"];

            _containerClient = new BlobContainerClient
                (connectionstring, containerName);

            _containerClient.CreateIfNotExists(PublicAccessType.Blob);

        }

        public async Task DeleteImageAsync(string imageName)
        {
            await this._containerClient.DeleteBlobIfExistsAsync(imageName);
        }

        public async Task<(string imageUrl, string imageName)> 
            UploadImageAsync(IFormFile file)
        {
            string extension = Path.GetExtension(file.FileName);
            string imageName = $"{Guid.NewGuid()}{extension}";

            BlobClient blobClient = _containerClient.GetBlobClient(imageName);

            var blobHttpHeaders = new BlobHttpHeaders
            {
                ContentType = file.ContentType
            };

            using var stream = file.OpenReadStream();

            await blobClient.UploadAsync(stream, blobHttpHeaders);

            return (blobClient.Uri.ToString(), imageName);
        }
    }
}
