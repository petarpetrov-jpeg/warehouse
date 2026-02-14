using Warehouse.Data.Models;

namespace Warehouse.Services.Interfaces
{
    public interface IOrderService
    {
        Task<bool> PlaceOrderAsync(string productId, int quantity);
    }
}