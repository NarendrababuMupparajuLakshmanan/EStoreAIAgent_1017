using MediatR;
using ProductAPI.Application.Commands;
using ProductAPI.Application.Mappers;
using ProductAPI.Core.DTOs;
using ProductAPI.Core.Models;
using ProductAPI.Core.Repository;
using ProductAPI.Core.Services;

namespace ProductAPI.Application.Handlers
{
    public class CreateProductCommandHandler
        : IRequestHandler<CreateProductCommand, ProductDTO>
    {
        private readonly IProductRepository _productRepository;
        private IAzureBlobService _azureBlobService;

        public CreateProductCommandHandler(
            IProductRepository productRepository,
            IAzureBlobService azureBlobService)
        {
            this._productRepository = productRepository;
            this._azureBlobService = azureBlobService;
        }


        public async Task<ProductDTO> Handle(CreateProductCommand request,
            CancellationToken cancellationToken)
        {
            ProductDTO productDTO = null;

            //Step 1: Check the request is Null or not
            if (request.CreateProductDTO == null)
                throw new Exception("Product Object is not null or Empty");

            //Step 2: Upload Image in the Azure Blob Storage
            if (request.CreateProductDTO.UploadImage != null)
            {
                var (imageName, imageUrl)
                    = await this._azureBlobService.UploadImageAsync
                            (request.CreateProductDTO.UploadImage);

                ProductModel productModel = new ProductModel()
                {
                    Id = Guid.NewGuid(),
                    ProductName = request.CreateProductDTO.ProductName,
                    ProductDescription = request.CreateProductDTO.ProductDescription,
                    BrandName = request.CreateProductDTO.BrandName,
                    CategoryName = request.CreateProductDTO.CategoryName,
                    ImageName = imageName,
                    ImageUrl = imageUrl,
                    Price = request.CreateProductDTO.Price,
                    Quantity = request.CreateProductDTO.Quantity
                };

                await this._productRepository.CreateProductAsync(productModel);

                productDTO = productModel.ToMapProductModel();
            }

            return productDTO;
        }
    }
}
