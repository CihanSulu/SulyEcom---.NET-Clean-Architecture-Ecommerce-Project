using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SulyEcom.Domain.Entities.Coupons;

namespace SulyEcom.Persistence.DataAccess.Configurations.Coupons
{
    public class CouponCategoryConfiguration : IEntityTypeConfiguration<CouponCategory>
    {
        public void Configure(EntityTypeBuilder<CouponCategory> builder)
        {
            builder.ToTable("tbl_coupon_categories");
            builder.HasKey(x => x.CouponCategoryID);
            builder.Property(x => x.CouponCategoryID).HasColumnName("coupon_category_id");
            builder.Property(x => x.CouponCategoryCouponID).HasColumnName("coupon_id");
            builder.Property(x => x.CouponCategoryCategoryID).HasColumnName("category_id");

            builder.HasIndex(x => new { x.CouponCategoryCouponID, x.CouponCategoryCategoryID }).IsUnique();

            builder.HasOne(x => x.Coupon)
                .WithMany(x => x.CouponCategories)
                .HasForeignKey(x => x.CouponCategoryCouponID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Category)
                .WithMany() 
                .HasForeignKey(x => x.CouponCategoryCategoryID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
