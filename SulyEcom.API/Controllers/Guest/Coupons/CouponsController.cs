using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SulyEcom.Application.Interfaces.Features.Guest.Coupons;

namespace SulyEcom.API.Controllers.Guest.Coupons
{
    [Route("api/[controller]")]
    [ApiController]
    public class CouponsController(ICouponService _CouponService) : ControllerBase
    {
        [HttpGet("{CouponName:minlength(1)}")]
        public async Task<IActionResult> GetCoupon(string CouponName)
        {
            var response = await _CouponService.GetCoupon(CouponName);
            return StatusCode((int)response.StatuCode, response);
        }
    }
}
