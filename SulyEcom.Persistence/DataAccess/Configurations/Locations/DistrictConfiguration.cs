using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SulyEcom.Domain.Entities.Locations;

namespace SulyEcom.Persistence.DataAccess.Configurations.Locations
{
    public class DistrictConfiguration : IEntityTypeConfiguration<District>
    {
        public void Configure(EntityTypeBuilder<District> builder)
        {
            builder.ToTable("tbl_location_districts");

            builder.HasKey(x => x.DistrictID);

            builder.Property(x => x.DistrictID)
                .HasColumnName("district_id")
                .ValueGeneratedNever();

            builder.Property(x => x.DistrictCityID)
                .HasColumnName("district_city_id");

            builder.Property(x => x.DistrictName)
                .HasColumnName("district_name")
                .HasMaxLength(50)
                .IsRequired();

            // "Merkez" gibi isimler birçok ilde var ama bir ilin içinde ilçe adı tekrar edemez.
            // city_id ile başladığı için "ilin ilçelerini isme göre listele" sorgusunu ve FK index'ini de karşılar
            builder.HasIndex(x => new { x.DistrictCityID, x.DistrictName })
                .IsUnique();

            builder.HasOne(x => x.City)
                .WithMany()
                .HasForeignKey(x => x.DistrictCityID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
