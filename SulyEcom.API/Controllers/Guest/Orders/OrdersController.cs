using Microsoft.AspNetCore.Mvc;
using SulyEcom.Application.Interfaces.Features.Guest.Orders;
using SulyEcom.Application.Models.Orders;

namespace SulyEcom.API.Controllers.Guest.Orders
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController(IOrderService _OrderService) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CreateOrder(CreateOrderRequest Request)
        {
            var response = await _OrderService.CreateOrder(Request);
            return StatusCode((int)response.StatuCode, response);
        }
    }
}
