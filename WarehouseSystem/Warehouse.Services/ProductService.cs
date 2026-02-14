using Warehouse.Data.Models;
using Warehouse.Data.Repositories;
using Warehouse.Services.Interfaces;

namespace Warehouse.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<List<Product>> GetAllProductsAsync() =>
            await _productRepository.GetAllAsync();

        public async Task<Product> GetProductByIdAsync(string id) =>
            await _productRepository.GetByIdAsync(id);

        public async Task CreateProductAsync(Product product) =>
            await _productRepository.CreateAsync(product);

        public async Task DeleteProductAsync(string id) =>
            await _productRepository.DeleteAsync(id);
    }
}