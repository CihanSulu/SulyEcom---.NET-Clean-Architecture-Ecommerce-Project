using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SulyEcom.Domain.Entities.Products;
using SulyEcom.Persistence.DataAccess.Configurations.Common;

namespace SulyEcom.Persistence.DataAccess.Configurations.Products
{
    public class ProductDiscountConfiguration : IEntityTypeConfiguration<ProductDiscount>
    {
        public void Configure(EntityTypeBuilder<ProductDiscount> builder)
        {
            builder.ToTable("tbl_product_discounts");

            builder.HasKey(x => x.ProductDiscountID);

            builder.Property(x => x.ProductDiscountID)
                .HasColumnName("product_discount_id");

            builder.Property(x => x.ProductDiscountProductID)
                .HasColumnName("product_id");

            builder.Property(x => x.ProductDiscountType)
                .HasColumnName("product_discount_type");

            builder.Property(x => x.ProductDiscountValue)
                .HasColumnName("product_discount_value")
                .HasPrecision(18, 2);

            builder.ConfigureBaseEntity();

            builder.HasOne(x => x.Product)
                .WithMany(x => x.ProductDiscounts)
                .HasForeignKey(x => x.ProductDiscountProductID)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
