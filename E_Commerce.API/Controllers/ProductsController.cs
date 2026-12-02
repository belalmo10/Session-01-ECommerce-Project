using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Products;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }
        [HttpGet]
        public async Task<ActionResult<Result<IReadOnlyList<ProductDto>>>> GetAllProducts(CancellationToken ct = default)
        {
            var products = await _productService.GetAllProductsAsync(ct);
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Result<ProductDto>>> GetProductById(int id , CancellationToken ct = default)
        {
            var product = await _productService.GetProductByIdAsync(id , ct);
            return Ok(product);
        }
        [HttpGet("brands")]
        public async Task<ActionResult<Result<IReadOnlyList<BrandDto>>>> GetAllBrands(CancellationToken ct = default)
        {
            var brands = await _productService.GetAllBrandsAsync(ct);
            return Ok(brands);
        }
        [HttpGet("types")]
        public async Task<ActionResult<Result<IReadOnlyList<TypeDto>>>> GetAllTypes(CancellationToken ct = default)
        {
            var types = await _productService.GetAllTypesAsync(ct);
            return Ok(types);
        }

    }
}
