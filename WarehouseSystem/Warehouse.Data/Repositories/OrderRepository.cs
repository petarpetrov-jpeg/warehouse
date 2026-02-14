using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Warehouse.Data.Configuration;
using Warehouse.Data.Models;

namespace Warehouse.Data.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly IMongoCollection<Order> _orders;

        public OrderRepository(IOptionsMonitor<MongoDbSettings> settings)
        {
            var database = new MongoClient(settings.CurrentValue.ConnectionString)
                .GetDatabase(settings.CurrentValue.DatabaseName);

            _orders = database.GetCollection<Order>("Orders");
        }

        public async Task CreateOrderAsync(Order order) =>
            await _orders.InsertOneAsync(order);

        public async Task<List<Order>> GetAllOrdersAsync() =>
            await _orders.Find(_ => true).ToListAsync();
    }
}