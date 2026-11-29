using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SulyEcom.Domain.Entities.SiteConfigs;
using SulyEcom.Persistence.DataAccess.Configurations.Common;

namespace SulyEcom.Persistence.DataAccess.Configurations.SiteConfigs
{
    internal class SiteConfigConfiguration : IEntityTypeConfiguration<SiteConfig>
    {
        public void Configure(EntityTypeBuilder<SiteConfig> builder)
        {
            builder.ToTable("tbl_siteconfig");

            builder.HasKey(x => x.ConfigID);

            builder.Property(x => x.ConfigID).HasColumnName("config_id");
            builder.Property(x => x.ConfigSiteName).HasColumnName("config_sitename").HasMaxLength(200).IsRequired();
            builder.Property(x => x.ConfigSiteUrl).HasColumnName("config_siteurl").HasMaxLength(200).IsRequired();
            builder.Property(x => x.ConfigSiteFavicon).HasColumnName("config_sitefavicon").HasMaxLength(200);
            builder.Property(x => x.ConfigSiteLogo1).HasColumnName("config_logo1").HasMaxLength(200);
            builder.Property(x => x.ConfigSiteLogo2).HasColumnName("config_logo2").HasMaxLength(200);
            builder.Property(x => x.ConfigFooterDescription).HasColumnName("config_footerdescription").HasMaxLength(950);
            builder.Property(x => x.ConfigAboutDescription).HasColumnName("config_aboutdescription");
            builder.Property(x => x.ConfigPhone1).HasColumnName("config_phone1").HasMaxLength(15);
            builder.Property(x => x.ConfigPhone2).HasColumnName("config_phone2").HasMaxLength(15);
            builder.Property(x => x.ConfigEmail).HasColumnName("config_emailaddress").HasMaxLength(100);
            builder.Property(x => x.ConfigAddress1).HasColumnName("config_address1").HasMaxLength(500);
            builder.Property(x => x.ConfigAddress2).HasColumnName("config_address2").HasMaxLength(500);
            builder.Property(x => x.ConfigWhatsappNo).HasColumnName("config_whatsapp").HasMaxLength(15);
            builder.Property(x => x.ConfigFacebookUrl).HasColumnName("config_facebookurl").HasMaxLength(500);
            builder.Property(x => x.ConfigInstagramUrl).HasColumnName("config_instagramurl").HasMaxLength(500);
            builder.Property(x => x.ConfigXUrl).HasColumnName("config_xurl").HasMaxLength(500);
            builder.Property(x => x.ConfigYoutubeUrl).HasColumnName("config_youtubeurl").HasMaxLength(500);
            builder.Property(x => x.ConfigeTelegramUrl).HasColumnName("config_telegramurl").HasMaxLength(500);

            builder.ConfigureBaseEntity();
        }
    }
}
