namespace Warehouse.API.DTOs
{
    public class CreateOrderRequest
    {
        public string ProductId { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}