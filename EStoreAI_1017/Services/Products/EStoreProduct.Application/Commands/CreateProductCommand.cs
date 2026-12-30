using MediatR;
using ProductAPI.Core.DTOs;

namespace ProductAPI.Application.Commands
{
    public record CreateProductCommand
        (CreateProductDTO CreateProductDTO)
        : IRequest<ProductDTO>
    {
    }
}
