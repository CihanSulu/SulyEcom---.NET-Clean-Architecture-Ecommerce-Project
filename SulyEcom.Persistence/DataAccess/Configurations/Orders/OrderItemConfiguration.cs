using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SulyEcom.Domain.Entities.Orders;

namespace SulyEcom.Persistence.DataAccess.Configurations.Orders
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.ToTable("tbl_order_items");

            builder.HasKey(x => x.OrderItemID);

            builder.Property(x => x.OrderItemID)
                .HasColumnName("order_item_id");

            builder.Property(x => x.OrderItemOrderID)
                .HasColumnName("order_id");

            builder.Property(x => x.OrderItemProductID)
                .HasColumnName("product_id");

            builder.Property(x => x.OrderItemPrice)
                .HasColumnName("order_item_price")
                .HasPrecision(18, 2);

            builder.Property(x => x.OrderItemQuantity)
                .HasColumnName("order_item_quantity");

            builder.HasOne(x => x.Order)
                .WithMany(x => x.OrderItems)
                .HasForeignKey(x => x.OrderItemOrderID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.OrderItemProductID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
