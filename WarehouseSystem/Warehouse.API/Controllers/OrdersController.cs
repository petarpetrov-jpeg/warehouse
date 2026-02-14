using Microsoft.AspNetCore.Mvc;
using Warehouse.API.DTOs;
using Warehouse.Services.Interfaces;

namespace Warehouse.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost("buy")]
        public async Task<IActionResult> BuyProduct([FromBody] CreateOrderRequest request)
        {
            var success = await _orderService.PlaceOrderAsync(request.ProductId, request.Quantity);

            if (!success)
            {
                return BadRequest("Not enough quantity or product not found.");
            }

            return Ok("Order placed successfully.");
        }
    }
}