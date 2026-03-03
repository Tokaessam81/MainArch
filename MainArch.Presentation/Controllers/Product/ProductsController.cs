using MainArch.Application.Common.Dtos.ProductDtos;
using MainArch.Application.Common.Specifications.ProductSpecs;
using MainArch.Application.Services.Contract.Product;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Concurrent;

namespace MainArch.Presentation.Controllers.Product
{
    public class ProductsController : BaseApiController
    {
        private readonly IProductService _productService;
        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }
        [HttpGet]
        public IActionResult GetProducts([FromQuery]ProductSpecParams specParams)
        {
            var result = _productService.GetAllProducts(specParams);
            return HandlePagedResult(result);

        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(Guid id)
        {
            var result = await _productService.GetProductByIdAsync(id);
            return HandleResult(result);
        }

    }
}
