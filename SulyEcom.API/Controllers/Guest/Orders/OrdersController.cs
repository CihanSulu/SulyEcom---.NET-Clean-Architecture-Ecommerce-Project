using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.Interfaces.Features.Guest.Orders;
using SulyEcom.Application.Models.Orders;
using SulyEcom.Domain.Enums.Users;

namespace SulyEcom.API.Controllers.Guest.Orders
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController(IOrderService _OrderService) : ControllerBase
    {
        [Authorize(Roles = nameof(UserRoleEnum.Admin))]
        [HttpGet]
        public async Task<IActionResult> GetOrders([FromQuery] PaginationParams Query)
        {
            var response = await _OrderService.GetOrders(Query);
            return StatusCode((int)response.StatuCode, response);
        }

        [Authorize(Roles = nameof(UserRoleEnum.Admin))]
        [HttpGet("{Id:int:min(1)}")]
        public async Task<IActionResult> GetOrderDetail(int Id)
        {
            var response = await _OrderService.GetOrderDetail(Id);
            return StatusCode((int)response.StatuCode, response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(CreateOrderRequest Request)
        {
            var response = await _OrderService.CreateOrder(Request);
            return StatusCode((int)response.StatuCode, response);
        }

        [Authorize(Roles = nameof(UserRoleEnum.Admin))]
        [HttpPatch("{Id:int:min(1)}/type")]
        public async Task<IActionResult> UpdateOrderType([FromBody] UpdateOrderTypeRequest Request, int Id)
        {
            var response = await _OrderService.UpdateOrderType(Request, Id);
            return StatusCode((int)response.StatuCode, response);
        }
    }
}
