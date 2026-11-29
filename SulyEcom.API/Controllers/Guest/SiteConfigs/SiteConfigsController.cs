using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SulyEcom.Application.Interfaces.Features.Guest.SiteConfigs;
using SulyEcom.Application.Models.SiteConfigs;
using SulyEcom.Domain.Enums.Users;

namespace SulyEcom.API.Controllers.Guest.SiteConfigs
{
    [Route("api/[controller]")]
    [ApiController]
    public class SiteConfigsController(ISiteConfigService _SiteConfigService) : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var response = _SiteConfigService.GetConfigs();
            return StatusCode((int)response.StatuCode, response);
        }

        [Authorize(Roles = nameof(UserRoleEnum.Admin))]
        [HttpPost]
        public async Task<IActionResult> UpdateOrCreate([FromForm] UpdateSiteConfigRequest Request, CancellationToken cancellationToken)
        {
            var response = await _SiteConfigService.UpdateOrCreateConfigAsync(Request, cancellationToken);
            return StatusCode((int)response.StatuCode, response);
        }

        [Authorize(Roles = nameof(UserRoleEnum.Admin))]
        [HttpDelete("{Type:regex(^(Logo1|Logo2|Favicon)$)}")]
        public async Task<IActionResult> DeleteImage(string Type, CancellationToken cancellationToken)
        {
            var response = await _SiteConfigService.DeleteImage(Type, cancellationToken);
            return StatusCode((int)response.StatuCode, response);
        }
    }
}
