using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SulyEcom.Application.Interfaces.Features.Guest.Sliders;
using SulyEcom.Application.Models.Sliders;
using SulyEcom.Domain.Enums.Users;

namespace SulyEcom.API.Controllers.Guest.Sliders
{
    [Route("api/[controller]")]
    [ApiController]
    public class SlidersController(ISliderService _SliderService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var response = await _SliderService.GetSliders();
            return StatusCode((int)response.StatuCode, response);
        }

        [Authorize(Roles = nameof(UserRoleEnum.Admin))]
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CreateSliderRequest Request, CancellationToken cancellationToken)
        {
            var response = await _SliderService.CreateSliderAsync(Request, cancellationToken);
            return StatusCode((int)response.StatuCode, response);
        }

        [Authorize(Roles = nameof(UserRoleEnum.Admin))]
        [HttpPut("{Id:int:min(1)}")]
        public async Task<IActionResult> Update([FromForm] UpdateSliderRequest Request, int Id, CancellationToken cancellationToken)
        {
            var response = await _SliderService.UpdateSliderAsync(Request, Id, cancellationToken);
            return StatusCode((int)response.StatuCode, response);
        }

        [Authorize(Roles = nameof(UserRoleEnum.Admin))]
        [HttpPatch("ranking")]
        public async Task<IActionResult> UpdateRanking([FromBody] UpdateSliderRankingRequest Request)
        {
            var response = await _SliderService.UpdateSliderRankingAsync(Request);
            return StatusCode((int)response.StatuCode, response);
        }

        [Authorize(Roles = nameof(UserRoleEnum.Admin))]
        [HttpDelete("{Id:int:min(1)}")]
        public async Task<IActionResult> Delete(int Id)
        {
            var response = await _SliderService.DeleteSliderAsync(Id);
            return StatusCode((int)response.StatuCode, response);
        }
    }
}
