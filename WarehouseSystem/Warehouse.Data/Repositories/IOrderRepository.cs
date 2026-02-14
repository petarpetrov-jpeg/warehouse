using Warehouse.Data.Models;

namespace Warehouse.Data.Repositories
{
    public interface IOrderRepository
    {
        Task CreateOrderAsync(Order order);
        Task<List<Order>> GetAllOrdersAsync();
    }
}