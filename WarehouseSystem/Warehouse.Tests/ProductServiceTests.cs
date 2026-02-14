using Moq;
using Xunit;
using Warehouse.Data.Models;
using Warehouse.Data.Repositories;
using Warehouse.Services;

namespace Warehouse.Tests
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> _mockRepo;
        private readonly ProductService _productService;

        public ProductServiceTests()
        {
            _mockRepo = new Mock<IProductRepository>();
            _productService = new ProductService(_mockRepo.Object);
        }

        [Fact]
        public async Task GetProductByIdAsync_WhenProductExists_ShouldReturnProduct()
        {
            // ÏÎÇÈÒÈÂÅÍ ÑÖÅÍÀÐÈÉ

            string existingId = "123";
            var fakeProduct = new Product { Name = "Òåñò Ïðîäóêò" };

            _mockRepo.Setup(repo => repo.GetByIdAsync(existingId))
                     .ReturnsAsync(fakeProduct);

            var result = await _productService.GetProductByIdAsync(existingId);

            Assert.NotNull(result);
            Assert.Equal("Òåñò Ïðîäóêò", result.Name);
        }

        [Fact]
        public async Task GetProductByIdAsync_WhenProductDoesNotExist_ShouldReturnNull()
        {
            // ÍÅÃÀÒÈÂÅÍ ÑÖÅÍÀÐÈÉ

            string invalidId = "999";

            _mockRepo.Setup(repo => repo.GetByIdAsync(invalidId))
                     .ReturnsAsync((Product)null);

            var result = await _productService.GetProductByIdAsync(invalidId);

            Assert.Null(result);
        }
    }
}