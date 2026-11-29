using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SulyEcom.Domain.Entities.Products;

namespace SulyEcom.Persistence.DataAccess.Configurations.Products
{
    public class ProductCategoryConfiguration : IEntityTypeConfiguration<ProductCategory>
    {
        public void Configure(EntityTypeBuilder<ProductCategory> builder)
        {
            builder.ToTable("tbl_product_categories");

            builder.HasKey(x => x.ProductCategoryID);

            builder.Property(x => x.ProductCategoryID)
                .HasColumnName("product_category_id");

            builder.Property(x => x.ProductCategoryProductID)
                .HasColumnName("product_id");

            builder.Property(x => x.ProductCategoryCategoryID)
                .HasColumnName("category_id");

            builder.HasIndex(x => new { x.ProductCategoryProductID, x.ProductCategoryCategoryID })
                .IsUnique();

            builder.HasOne(x => x.Product)
                .WithMany(x => x.ProductCategories)
                .HasForeignKey(x => x.ProductCategoryProductID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Category)
                .WithMany(x => x.CategoryProducts)
                .HasForeignKey(x => x.ProductCategoryCategoryID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
