using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SulyEcom.Application.Interfaces.Features.Guest.Enums;

namespace SulyEcom.API.Controllers.Guest.Enums
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnumsController(IEnumService _EnumService) : ControllerBase
    {
        [HttpGet("discount-types")] public IActionResult GetDiscountType() => Ok(_EnumService.GetDiscountTypes());
        [HttpGet("payment-types")] public IActionResult GetOrderPaymentType() => Ok(_EnumService.GetOrderPaymentTypes());
        [HttpGet("order-types")][Authorize] public IActionResult GetOrderType() => Ok(_EnumService.GetOrderTypes());
        [HttpGet("comment-stars")] public IActionResult GetProductCommentStar() => Ok(_EnumService.GetProductCommentStars());
        [HttpGet("user-roles")] public IActionResult GetUserRole() => Ok(_EnumService.GetUserRoles());
    }
}
