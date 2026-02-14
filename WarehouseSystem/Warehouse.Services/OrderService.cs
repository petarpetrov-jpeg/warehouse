using Warehouse.Data.Models;
using Warehouse.Data.Repositories;
using Warehouse.Services.Interfaces;

namespace Warehouse.Services
{
    public class OrderService : IOrderService
    {
        private readonly IProductRepository _productRepository;
        private readonly IOrderRepository _orderRepository;

        public OrderService(IProductRepository productRepository, IOrderRepository orderRepository)
        {
            _productRepository = productRepository;
            _orderRepository = orderRepository;
        }

        public async Task<bool> PlaceOrderAsync(string productId, int quantity)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null)
            {
                return false;
            }

            if (product.Quantity < quantity)
            {
                return false;
            }

            product.Quantity -= quantity;
            await _productRepository.UpdateAsync(product.Id!, product);

            var order = new Order
            {
                ProductId = productId,
                QuantitySold = quantity,
                TotalPrice = product.Price * quantity,
                OrderDate = DateTime.UtcNow
            };

            await _orderRepository.CreateOrderAsync(order);

            return true;
        }
    }
}