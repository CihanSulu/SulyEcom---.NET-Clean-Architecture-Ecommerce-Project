using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SulyEcom.Application.Interfaces.Features.Guest.Users;
using SulyEcom.Application.Models.User;

namespace SulyEcom.API.Controllers.Guest.Users
{
    [Route("api/User/address")]
    [Tags("User")]
    [ApiController]
    [Authorize]
    public class UserAddressController(IUserAddressService _UserAddressService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAddresses()
        {
            var response = await _UserAddressService.GetAddresses();
            return StatusCode((int)response.StatuCode, response);
        }

        [HttpGet("{Id:int:min(1)}")]
        public async Task<IActionResult> GetAddress(int Id)
        {
            var response = await _UserAddressService.GetAddress(Id);
            return StatusCode((int)response.StatuCode, response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAddress([FromBody] UserAddressRequest Request)
        {
            var response = await _UserAddressService.CreateAddress(Request);
            return StatusCode((int)response.StatuCode, response);
        }

        [HttpPut("{Id:int:min(1)}")]
        public async Task<IActionResult> UpdateAddress([FromBody] UserAddressRequest Request, int Id)
        {
            var response = await _UserAddressService.UpdateAddress(Request, Id);
            return StatusCode((int)response.StatuCode, response);
        }

        [HttpDelete("{Id:int:min(1)}")]
        public async Task<IActionResult> DeleteAddress(int Id)
        {
            var response = await _UserAddressService.DeleteAddress(Id);
            return StatusCode((int)response.StatuCode, response);
        }
    }
}
