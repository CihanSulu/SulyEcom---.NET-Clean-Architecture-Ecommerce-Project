using Microsoft.AspNetCore.Http;

namespace SulyEcom.Application.Models.SiteConfigs
{
    public record UpdateSiteConfigRequest(
        string ConfigSiteName,
        string ConfigSiteUrl,
        string? ConfigFooterDescription,
        string? ConfigAboutDescription ,
        string? ConfigPhone1,
        string? ConfigPhone2,
        string? ConfigEmail,
        string? ConfigAddress1,
        string? ConfigAddress2,
        string? ConfigWhatsappNo,
        string? ConfigFacebookUrl,
        string? ConfigInstagramUrl,
        string? ConfigXUrl,
        string? ConfigYoutubeUrl,
        string? ConfigeTelegramUrl,
        IFormFile? Logo1File,
        IFormFile? Logo2File,
        IFormFile? FaviconFile
    );
}
