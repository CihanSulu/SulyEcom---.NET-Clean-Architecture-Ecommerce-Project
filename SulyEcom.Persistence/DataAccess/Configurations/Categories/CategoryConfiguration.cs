using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SulyEcom.Domain.Entities.Categories;
using SulyEcom.Persistence.DataAccess.Configurations.Common;

namespace SulyEcom.Persistence.DataAccess.Configurations.Categories
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("tbl_categories");

            builder.HasKey(x => x.CategoryID);

            builder.Property(x => x.CategoryID)
                .HasColumnName("category_id");

            builder.Property(x => x.CategoryName)
                .HasColumnName("category_name")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.CategorySlug)
                .HasColumnName("category_slug")
                .HasMaxLength(150)
                .IsUnicode(false);

            builder.Property(x => x.CategoryCoverImgUrl)
                .HasColumnName("category_cover_image")
                .HasMaxLength(500);

            builder.Property(x => x.CategoryParentID)
                .HasColumnName("category_parentid");

            builder.ConfigureBaseEntity();

            // Silinmiş (is_deleted = 1) kayıtların slug'ı tekrar kullanılabilsin diye filtreli
            builder.HasIndex(x => x.CategorySlug)
                .IsUnique()
                .HasFilter("[category_slug] IS NOT NULL AND [is_deleted] = 0");

            builder.HasMany(x => x.SubCategories)
            .WithOne()
            .HasForeignKey(x => x.CategoryParentID)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
