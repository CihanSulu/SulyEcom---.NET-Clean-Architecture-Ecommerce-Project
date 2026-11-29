using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SulyEcom.Domain.Entities.Coupons;
using SulyEcom.Persistence.DataAccess.Configurations.Common;

namespace SulyEcom.Persistence.DataAccess.Configurations.Coupons
{
    public class CouponConfiguration : IEntityTypeConfiguration<Coupon>
    {
        public void Configure(EntityTypeBuilder<Coupon> builder)
        {
            builder.ToTable("tbl_coupons");

            builder.HasKey(x => x.CouponID);

            builder.Property(x => x.CouponID)
                .HasColumnName("coupon_id");

            builder.Property(x => x.CouponCode)
                .HasColumnName("coupon_code")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.CouponDescription)
                .HasColumnName("coupon_description")
                .HasMaxLength(500);

            builder.Property(x => x.CouponType)
                .HasColumnName("coupon_type")
                .IsRequired();

            builder.Property(x => x.CouponValue)
                .HasColumnName("coupon_value")
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(x => x.CouponMinimumCartTotal)
                .HasColumnName("coupon_min_cart_total")
                .HasPrecision(18, 2);

            builder.Property(x => x.CouponOnlyIsUser)
                .HasColumnName("coupon_is_member_only")
                .HasDefaultValue(false)
                .IsRequired();

            builder.Property(x => x.CouponUserLimit)
                .HasColumnName("coupon_usage_limit_per_user");

            builder.Property(x => x.CouponTotalUsageLimit)
                .HasColumnName("coupon_total_usage_limit");

            builder.Property(x => x.CouponActive)
                .HasColumnName("coupon_is_active")
                .IsRequired();

            builder.Property(x => x.CouponStartDate)
                .HasColumnName("coupon_start_date");

            builder.Property(x => x.CouponEndDate)
                .HasColumnName("coupon_end_date");

            builder.ConfigureBaseEntity();

            builder.HasIndex(x => x.CouponCode)
                .IsUnique()
                .HasFilter("[is_deleted] = 0");

        }
    }
}
