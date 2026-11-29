using SulyEcom.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SulyEcom.Domain.Entities.SiteConfigs
{
    public class SiteConfig : IBaseEntity
    {
        public int ConfigID { get; set; }
        public string ConfigSiteName { get; set; } = default!;
        public string ConfigSiteUrl { get; set; } = default!;
        public string? ConfigSiteFavicon { get; set; }
        public string? ConfigSiteLogo1 { get; set; } 
        public string? ConfigSiteLogo2 { get; set; }
        public string? ConfigFooterDescription { get; set; }
        public string? ConfigAboutDescription { get; set; }
        public string? ConfigPhone1 { get; set; }
        public string? ConfigPhone2 { get; set; }
        public string? ConfigEmail { get; set; }
        public string? ConfigAddress1 { get; set; }
        public string? ConfigAddress2 { get; set; }
        public string? ConfigWhatsappNo { get; set; }
        public string? ConfigFacebookUrl { get; set; }
        public string? ConfigInstagramUrl { get; set; }
        public string? ConfigXUrl { get; set; }
        public string? ConfigYoutubeUrl { get; set; }
        public string? ConfigeTelegramUrl { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime UpdateAt { get; set; }
    }
}
