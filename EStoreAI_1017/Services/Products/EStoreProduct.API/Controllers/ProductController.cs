using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductAPI.Application.Commands;
using ProductAPI.Application.Queries;
using ProductAPI.Core.DTOs;

namespace EStoreAI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProductController(IMediator mediator)
        {
            this._mediator = mediator;
        }

        [HttpGet]
        [Route("GetAllProducts")]
        public IActionResult GetAllProductsAsync()
        {
            var query = new GetAllProductQuery();

            var result = this._mediator.Send(query).Result;

            return Ok(result);
        }

        [HttpGet]
        [Route("GetProductById/{Id:guid}")]
        public IActionResult GetProductById(Guid Id, 
            CancellationToken cancellationToken)
        {
            var query = new GetProductByIdQuery(Id);

            var result = this._mediator.Send(query, cancellationToken).Result;

            return Ok(result);
        }

        [HttpDelete]
        [Route("DeleteProductById/{Id:guid}")]
        public async Task<IActionResult> DeleteProductById(Guid Id,
            CancellationToken cancellationToken)
        {
            var command = new DeleteProductByIdCommand(Id);
            var result = await this._mediator.Send(command, cancellationToken);
            return Ok(result);
        }

        [HttpPost]
        [Route("CreateProduct")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult>
            CreateProduct([FromForm] CreateProductDTO createProductDTO)
        {
            var command = new CreateProductCommand(createProductDTO);

            var result = this._mediator.Send(command).Result;

            return Ok(result);
        }
    }
}
