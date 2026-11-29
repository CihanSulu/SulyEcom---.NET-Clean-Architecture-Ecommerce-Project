using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.Interfaces.Features.Guest.Users;

namespace SulyEcom.API.Controllers.Guest.Users
{
    [Route("api/User/wishlist")]
    [Tags("User")]
    [ApiController]
    [Authorize]
    public class UserWishListController(IUserWishListService _UserWishListService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetWishList([FromQuery] PaginationParams Query)
        {
            var response = await _UserWishListService.GetWishlist(Query);
            return StatusCode((int)response.StatuCode, response);
        }

        [HttpPost("{ProductID:int:min(1)}")]
        public async Task<IActionResult> AddWishList(int ProductID)
        {
            var response = await _UserWishListService.AddWishList(ProductID);
            return StatusCode((int)response.StatuCode, response);
        }

        [HttpDelete("{ProductID:int:min(1)}")]
        public async Task<IActionResult> RemoveWishList(int ProductID)
        {
            var response = await _UserWishListService.RemoveWishList(ProductID);
            return StatusCode((int)response.StatuCode, response);
        }
    }
}
