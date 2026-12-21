using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SulyEcom.Application.Interfaces.Features.Guest.Users;
using SulyEcom.Application.Models.User;

namespace SulyEcom.API.Controllers.Guest.Users
{
    [Route("api/User")]
    [Tags("User")]
    [ApiController]
    public class UserController(IUserService _UserService) : ControllerBase
    {
        [HttpPost("login")]
        public async Task<IActionResult> Post([FromBody] UserLoginRequest Request)
        {
            var response = await _UserService.Login(Request);
            return StatusCode((int)response.StatuCode, response);
        }

        [HttpPost("refreshtoken")]
        public async Task<IActionResult> Post([FromBody] UserLoginWithRefreshTokenRequest Request)
        {
            var response = await _UserService.LoginWithRefreshToken(Request);
            return StatusCode((int)response.StatuCode, response);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Post([FromBody] UserRegisterRequest Request)
        {
            var response = await _UserService.Register(Request);
            return StatusCode((int)response.StatuCode, response);
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> Post([FromBody] UserSendForgotPasswordRequest Request)
        {
            var response = await _UserService.ForgotPasswordCreateKey(Request);
            return StatusCode((int)response.StatuCode, response);
        }

        [HttpGet("forgot-password/{Key:minlength(1)}")]
        public async Task<IActionResult> Get(string Key)
        {
            var response = await _UserService.ForgotPasswordKeyCheck(Key);
            return StatusCode((int)response.StatuCode, response);
        }

        [HttpPatch("forgot-password/{Key:minlength(1)}")]
        public async Task<IActionResult> Post(string Key, [FromBody] UserUpdatePasswordRequest Request)
        {
            var response = await _UserService.ReplacePassword(Key,Request);
            return StatusCode((int)response.StatuCode, response);
        }

        [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var response = await _UserService.GetProfile();
            return StatusCode((int)response.StatuCode, response);
        }

        [Authorize]
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UserUpdateRequest Request)
        {
            var response = await _UserService.UpdateProfile(Request);
            return StatusCode((int)response.StatuCode, response);
        }

        [Authorize]
        [HttpPatch("password")]
        public async Task<IActionResult> ChangePassword([FromBody] UserChangePasswordRequest Request)
        {
            var response = await _UserService.ChangePassword(Request);
            return StatusCode((int)response.StatuCode, response);
        }
    }
}
