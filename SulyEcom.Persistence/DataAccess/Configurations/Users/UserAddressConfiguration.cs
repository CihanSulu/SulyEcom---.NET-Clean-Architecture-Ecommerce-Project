using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SulyEcom.Domain.Entities.Users;
using SulyEcom.Persistence.DataAccess.Configurations.Common;

namespace SulyEcom.Persistence.DataAccess.Configurations.Users
{
    public class UserAddressConfiguration : IEntityTypeConfiguration<UserAddress>
    {
        public void Configure(EntityTypeBuilder<UserAddress> builder)
        {
            builder.ToTable("tbl_user_addresses");

            builder.HasKey(x => x.UserAddressID);

            builder.Property(x => x.UserAddressID)
                .HasColumnName("user_address_id");

            builder.Property(x => x.UserAddressUserID)
                .HasColumnName("user_id");

            builder.Property(x => x.UserAddressTitle)
                .HasColumnName("user_address_title")
                .HasMaxLength(50)
                .IsRequired();

            builder.ConfigureReceiver();
            builder.ConfigureBaseEntity();

            builder.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserAddressUserID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
