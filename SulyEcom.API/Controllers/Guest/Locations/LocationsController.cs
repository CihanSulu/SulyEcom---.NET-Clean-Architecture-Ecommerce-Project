using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SulyEcom.Application.Interfaces.Features.Guest.Locations;

namespace SulyEcom.API.Controllers.Guest.Locations
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationsController(ILocationService _LocationService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetCities()
        {
            var response = await _LocationService.GetCities();
            return StatusCode((int)response.StatuCode, response);
        }
        [HttpGet("{CityID:int}")]
        public async Task<IActionResult> GetCities(int CityID)
        {
            var response = await _LocationService.GetDistricts(CityID);
            return StatusCode((int)response.StatuCode, response);
        }
    }
}
