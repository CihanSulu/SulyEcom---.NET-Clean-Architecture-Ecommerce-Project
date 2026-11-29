using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SulyEcom.Domain.Entities.Coupons;
using SulyEcom.Persistence.DataAccess.Configurations.Common;

namespace SulyEcom.Persistence.DataAccess.Configurations.Coupons
{
    public class CouponLogConfiguration : IEntityTypeConfiguration<CouponLog>
    {
        public void Configure(EntityTypeBuilder<CouponLog> builder)
        {
            builder.ToTable("tbl_coupon_logs");

            builder.HasKey(x => x.CouponLogID);

            builder.Property(x => x.CouponLogID)
                .HasColumnName("coupon_log_id");

            builder.Property(x => x.CouponLogCouponID)
                .HasColumnName("coupon_id");

            builder.Property(x => x.CouponLogOrderID)
                .HasColumnName("order_id");

            builder.Property(x => x.CouponLogUserID)
                .HasColumnName("user_id");

            builder.ConfigureBaseEntity();

            // Bir siparişte tek kupon kullanılabilir
            builder.HasIndex(x => x.CouponLogOrderID)
                .IsUnique()
                .HasFilter("[is_deleted] = 0");

            // Kupon toplam / kullanıcı başı kullanım limiti sayımları için
            builder.HasIndex(x => new { x.CouponLogCouponID, x.CouponLogUserID });

            builder.HasOne(x => x.Coupon)
                .WithMany()
                .HasForeignKey(x => x.CouponLogCouponID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Order)
                .WithMany()
                .HasForeignKey(x => x.CouponLogOrderID)
                .OnDelete(DeleteBehavior.Restrict);

            // Misafir siparişlerinde üye olmayacağı için opsiyonel
            builder.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.CouponLogUserID)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
