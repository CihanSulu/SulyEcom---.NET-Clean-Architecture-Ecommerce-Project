using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SulyEcom.Domain.Entities.Users;
using SulyEcom.Persistence.DataAccess.Configurations.Common;

namespace SulyEcom.Persistence.DataAccess.Configurations.Users
{
    public class UserCartConfiguration : IEntityTypeConfiguration<UserCart>
    {
        public void Configure(EntityTypeBuilder<UserCart> builder)
        {
            builder.ToTable("tbl_user_carts");

            builder.HasKey(x => x.CartID);

            builder.Property(x => x.CartID)
                .HasColumnName("user_cart_id");

            builder.Property(x => x.CartUserID)
                .HasColumnName("user_id");

            builder.Property(x => x.CartProductID)
                .HasColumnName("product_id");

            builder.Property(x => x.CartProductQuantity)
                .HasColumnName("cart_quantity");

            builder.ConfigureBaseEntity();

            // Aynı ürün sepete ikinci kez satır olarak eklenmesin, adet artırılsın
            builder.HasIndex(x => new { x.CartUserID, x.CartProductID })
                .IsUnique()
                .HasFilter("[is_deleted] = 0");

            builder.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.CartUserID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.CartProductID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
