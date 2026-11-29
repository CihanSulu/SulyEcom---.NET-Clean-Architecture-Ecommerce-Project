using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SulyEcom.Domain.Entities.Users;
using SulyEcom.Persistence.DataAccess.Configurations.Common;

namespace SulyEcom.Persistence.DataAccess.Configurations.Users
{
    public class UserWishListConfiguration : IEntityTypeConfiguration<UserWishList>
    {
        public void Configure(EntityTypeBuilder<UserWishList> builder)
        {
            builder.ToTable("tbl_user_wish_lists");

            builder.HasKey(x => x.WishListID);

            builder.Property(x => x.WishListID)
                .HasColumnName("user_wish_list_id");

            builder.Property(x => x.WishListUserID)
                .HasColumnName("user_id");

            builder.Property(x => x.WishListProductID)
                .HasColumnName("product_id");

            builder.ConfigureBaseEntity();

            builder.HasIndex(x => new { x.WishListUserID, x.WishListProductID })
                .IsUnique()
                .HasFilter("[is_deleted] = 0");

            builder.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.WishListUserID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.WishListProductID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
