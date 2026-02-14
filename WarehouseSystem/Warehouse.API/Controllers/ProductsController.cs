using Microsoft.AspNetCore.Mvc;
using Warehouse.API.DTOs;
using Warehouse.Data.Models;
using Warehouse.Services.Interfaces;
using Mapster;
using FluentValidation;

namespace Warehouse.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IValidator<CreateProductRequest> _validator;

        public ProductsController(IProductService productService, IValidator<CreateProductRequest> validator)
        {
            _productService = productService;
            _validator = validator;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductRequest request)
        {
            var validationResult = await _validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var product = request.Adapt<Product>();
            await _productService.CreateProductAsync(product);
            return Ok(product);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _productService.GetAllProductsAsync();
            return Ok(products);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await _productService.DeleteProductAsync(id);
            return NoContent();
        }
    }
}