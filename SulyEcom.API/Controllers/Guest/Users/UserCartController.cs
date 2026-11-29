using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SulyEcom.Application.Interfaces.Features.Guest.Users;
using SulyEcom.Application.Models.User;

namespace SulyEcom.API.Controllers.Guest.Users
{
    [Route("api/User/cart")]
    [Tags("User")]
    [ApiController]
    [Authorize]
    public class UserCartController(IUserCartService _UserCartService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var response = await _UserCartService.GetCart();
            return StatusCode((int)response.StatuCode,response);
        }

        [HttpPost()]
        public async Task<IActionResult> AddOrUpdateCart(UserCartRequest Request)
        {
            var response = await _UserCartService.AddOrUpdateCart(Request);
            return StatusCode((int)response.StatuCode, response);
        }

        [HttpDelete("{ProductID:int:min(1)}")]
        public async Task<IActionResult> RemoveCart(int ProductID)
        {
            var response = await _UserCartService.RemoveCart(ProductID);
            return StatusCode((int)response.StatuCode, response);
        }
    }
}
