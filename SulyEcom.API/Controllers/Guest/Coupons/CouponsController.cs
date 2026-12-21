using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.Interfaces.Features.Guest.Coupons;
using SulyEcom.Application.Models.Coupons;
using SulyEcom.Domain.Enums.Users;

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

        [Authorize(Roles = nameof(UserRoleEnum.Admin))]
        [HttpGet]
        public async Task<IActionResult> GetCoupons([FromQuery] PaginationParams Query)
        {
            var response = await _CouponService.GetCoupons(Query);
            return StatusCode((int)response.StatuCode, response);
        }

        [Authorize(Roles = nameof(UserRoleEnum.Admin))]
        [HttpGet("{Id:int:min(1)}/logs")]
        public async Task<IActionResult> GetCouponLogs([FromQuery] PaginationParams Query, int Id)
        {
            var response = await _CouponService.GetCouponLogs(Query, Id);
            return StatusCode((int)response.StatuCode, response);
        }

        [Authorize(Roles = nameof(UserRoleEnum.Admin))]
        [HttpPost]
        public async Task<IActionResult> CreateCoupon([FromBody] CouponRequest Request)
        {
            var response = await _CouponService.CreateCoupon(Request);
            return StatusCode((int)response.StatuCode, response);
        }

        [Authorize(Roles = nameof(UserRoleEnum.Admin))]
        [HttpPut("{Id:int:min(1)}")]
        public async Task<IActionResult> UpdateCoupon([FromBody] CouponRequest Request, int Id)
        {
            var response = await _CouponService.UpdateCoupon(Request, Id);
            return StatusCode((int)response.StatuCode, response);
        }

        [Authorize(Roles = nameof(UserRoleEnum.Admin))]
        [HttpDelete("{Id:int:min(1)}")]
        public async Task<IActionResult> DeleteCoupon(int Id)
        {
            var response = await _CouponService.DeleteCoupon(Id);
            return StatusCode((int)response.StatuCode, response);
        }
    }
}
