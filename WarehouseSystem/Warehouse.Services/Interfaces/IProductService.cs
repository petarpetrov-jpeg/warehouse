using Warehouse.Data.Models;

namespace Warehouse.Services.Interfaces
{
    public interface IProductService
    {
        Task<List<Product>> GetAllProductsAsync();
        Task<Product> GetProductByIdAsync(string id);
        Task CreateProductAsync(Product product);
        Task DeleteProductAsync(string id);
    }
}