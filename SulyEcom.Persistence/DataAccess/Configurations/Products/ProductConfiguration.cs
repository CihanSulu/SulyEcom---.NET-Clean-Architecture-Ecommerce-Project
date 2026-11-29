using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SulyEcom.Domain.Entities.Products;
using SulyEcom.Persistence.DataAccess.Configurations.Common;

namespace SulyEcom.Persistence.DataAccess.Configurations.Products
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("tbl_products");

            builder.HasKey(x => x.ProductID);

            builder.Property(x => x.ProductID)
                .HasColumnName("product_id");

            builder.Property(x => x.ProductName)
                .HasColumnName("product_name")
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(x => x.ProductSlug)
                .HasColumnName("product_slug")
                .HasMaxLength(250)
                .IsUnicode(false)
                .IsRequired();

            // Editörden gelen HTML içerik tutulacağı için sınırsız
            builder.Property(x => x.ProductDescription)
                .HasColumnName("product_description")
                .HasColumnType("nvarchar(max)");

            builder.Property(x => x.ProductPrice)
                .HasColumnName("product_price")
                .HasPrecision(18, 2);

            builder.Property(x => x.ProductRate)
                .HasColumnName("product_rate")
                .HasPrecision(2, 1);

            builder.Property(x => x.ProductStock)
                .HasColumnName("product_stock");

            builder.Property(x => x.ProductIsPopular)
                .HasColumnName("product_is_popular")
                .HasDefaultValue(false)
                .IsRequired();

            builder.ConfigureBaseEntity();

            builder.HasIndex(x => x.ProductSlug)
                .IsUnique()
                .HasFilter("[is_deleted] = 0");
        }
    }
}
