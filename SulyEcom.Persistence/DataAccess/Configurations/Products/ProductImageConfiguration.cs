using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SulyEcom.Domain.Entities.Products;
using SulyEcom.Persistence.DataAccess.Configurations.Common;

namespace SulyEcom.Persistence.DataAccess.Configurations.Products
{
    public class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
    {
        public void Configure(EntityTypeBuilder<ProductImage> builder)
        {
            builder.ToTable("tbl_product_images");

            builder.HasKey(x => x.ProductImageID);

            builder.Property(x => x.ProductImageID)
                .HasColumnName("product_image_id");

            builder.Property(x => x.ProductImageProductID)
                .HasColumnName("product_id");

            builder.Property(x => x.ProductImageOriginalPath)
                .HasColumnName("product_image_original")
                .HasMaxLength(300)
                .IsUnicode(false)
                .IsRequired();

            builder.Property(x => x.ProductImageMediumPath)
                .HasColumnName("product_image_medium")
                .HasMaxLength(300)
                .IsUnicode(false)
                .IsRequired();

            builder.Property(x => x.ProductImageLargePath)
                .HasColumnName("product_image_large")
                .HasMaxLength(300)
                .IsUnicode(false)
                .IsRequired();

            builder.Property(x => x.ProductImageThumbnailPath)
                .HasColumnName("product_image_original_thumbnail")
                .HasMaxLength(300)
                .IsUnicode(false)
                .IsRequired();

            builder.Property(x => x.ProductImageIsCover)
                .HasColumnName("product_image_is_cover");

            builder.Property(x => x.ProductImageRanking)
                .HasColumnName("product_image_ranking");

            builder.ConfigureBaseEntity();

            builder.HasOne(x => x.Product)
                .WithMany(x => x.ProductImages)
                .HasForeignKey(x => x.ProductImageProductID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
