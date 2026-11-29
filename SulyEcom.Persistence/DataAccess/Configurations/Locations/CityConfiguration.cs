using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SulyEcom.Domain.Entities.Locations;

namespace SulyEcom.Persistence.DataAccess.Configurations.Locations
{
    public class CityConfiguration : IEntityTypeConfiguration<City>
    {
        public void Configure(EntityTypeBuilder<City> builder)
        {
            builder.ToTable("tbl_location_cities");

            builder.HasKey(x => x.CityID);

            builder.Property(x => x.CityID)
                .HasColumnName("city_id")
                .ValueGeneratedNever();

            builder.Property(x => x.CityName)
                .HasColumnName("city_name")
                .HasMaxLength(50)
                .IsRequired();

            // Aynı il iki kez eklenemesin
            builder.HasIndex(x => x.CityName)
                .IsUnique();
        }
    }
}
