using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SulyEcom.Domain.Entities.Sliders;
using SulyEcom.Persistence.DataAccess.Configurations.Common;

namespace SulyEcom.Persistence.DataAccess.Configurations.Sliders
{
    public class SliderConfiguration : IEntityTypeConfiguration<Slider>
    {
        public void Configure(EntityTypeBuilder<Slider> builder)
        {
            builder.ToTable("tbl_sliders");

            builder.HasKey(x => x.SliderID);

            builder.Property(x => x.SliderID)
                .HasColumnName("slider_id");

            builder.Property(x => x.SliderTitle)
                .HasColumnName("slider_title")
                .HasMaxLength(200);

            builder.Property(x => x.SliderDescription)
                .HasColumnName("slider_description")
                .HasMaxLength(500);

            builder.Property(x => x.SliderUrl)
                .HasColumnName("slider_url")
                .HasMaxLength(500);

            builder.ConfigureBaseEntity();
        }
    }
}
