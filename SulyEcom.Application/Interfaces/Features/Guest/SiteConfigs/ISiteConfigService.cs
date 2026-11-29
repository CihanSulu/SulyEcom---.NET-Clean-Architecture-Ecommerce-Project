using Microsoft.AspNetCore.Http;
using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Application.Models.SiteConfigs;

namespace SulyEcom.Application.Interfaces.Features.Guest.SiteConfigs
{
    public interface ISiteConfigService
    {
        IBaseResult GetConfigs(); 
        Task<IBaseResult> DeleteImage(string Type, CancellationToken cancellationToken);
        Task<IBaseResult> UpdateOrCreateConfigAsync(UpdateSiteConfigRequest Request, CancellationToken cancellationToken);
    }
}
