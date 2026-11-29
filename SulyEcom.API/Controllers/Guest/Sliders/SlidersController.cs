using Microsoft.AspNetCore.Mvc;
using SulyEcom.Application.Interfaces.Features.Guest.Sliders;

namespace SulyEcom.API.Controllers.Guest.Sliders
{
    [Route("api/[controller]")]
    [ApiController]
    public class SlidersController : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get(ISliderService _SliderService)
        {
            var response = await _SliderService.GetSliders();
            return StatusCode((int)response.StatuCode, response);
        }
    }
}
