using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.Interfaces.Features.Guest.Orders;

namespace SulyEcom.API.Controllers.Guest.Users
{
    [Route("api/User/orders")]
    [Tags("User")]
    [ApiController]
    [Authorize]
    public class UserOrderController(IOrderService _OrderService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetOrders([FromQuery] PaginationParams Query)
        {
            var response = await _OrderService.GetUserOrders(Query);
            return StatusCode((int)response.StatuCode, response);
        }

        [HttpGet("{OrderCode:minlength(1)}")]
        public async Task<IActionResult> GetOrder(string OrderCode)
        {
            var response = await _OrderService.GetUserOrderDetail(OrderCode);
            return StatusCode((int)response.StatuCode, response);
        }
    }
}
