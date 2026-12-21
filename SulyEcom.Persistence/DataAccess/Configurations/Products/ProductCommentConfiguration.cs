using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SulyEcom.Domain.Entities.Products;
using SulyEcom.Persistence.DataAccess.Configurations.Common;

namespace SulyEcom.Persistence.DataAccess.Configurations.Products
{
    public class ProductCommentConfiguration : IEntityTypeConfiguration<ProductComment>
    {
        public void Configure(EntityTypeBuilder<ProductComment> builder)
        {
            builder.ToTable("tbl_product_comments");

            builder.HasKey(x => x.CommentID);

            builder.Property(x => x.CommentID)
                .HasColumnName("product_comment_id");

            builder.Property(x => x.CommentProductID)
                .HasColumnName("product_id");

            builder.Property(x => x.CommentName)
                .HasColumnName("comment_name")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.CommentSurname)
                .HasColumnName("comment_surname")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.CommentStar)
                .HasColumnName("comment_star");

            builder.Property(x => x.CommentContent)
                .HasColumnName("comment_content")
                .HasMaxLength(1000)
                .IsRequired();

            builder.Property(x => x.CommentApproved)
                .HasColumnName("comment_approved")
                .HasDefaultValue(false).IsRequired();

            builder.ConfigureBaseEntity();
            builder.HasQueryFilter(x => !x.IsDeleted && x.CommentApproved);

            builder.HasOne(x => x.Product)
                .WithMany(x => x.ProductComments)
                .HasForeignKey(x => x.CommentProductID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
