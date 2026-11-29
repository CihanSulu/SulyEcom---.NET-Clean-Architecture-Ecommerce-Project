using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SulyEcom.Domain.Entities.Orders;
using SulyEcom.Domain.Enums.Order;
using SulyEcom.Persistence.DataAccess.Configurations.Common;

namespace SulyEcom.Persistence.DataAccess.Configurations.Orders
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("tbl_orders");

            builder.HasKey(x => x.OrderID);

            builder.Property(x => x.OrderID)
                .HasColumnName("order_id");

            builder.Property(x => x.OrderCode)
                .HasColumnName("order_code")
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsRequired();

            builder.Property(x => x.OrderUserID)
                .HasColumnName("user_id");

            builder.Property(x => x.OrderUserAddressID)
                .HasColumnName("user_address_id");

            builder.Property(x => x.OrderCartTotal)
                .IsRequired()
                .HasColumnName("order_cart_total")
                .HasPrecision(18, 2);

            builder.Property(x => x.OrderPaymentType)
                .IsRequired()
                .HasColumnName("order_payment_type");

            builder.Property(x => x.OrderType)
                .IsRequired()
                .HasDefaultValue(OrderTypeEnum.NewOrder)
                .HasColumnName("order_status");

            builder.Property(x => x.OrderCouponID)
                .HasColumnName("order_coupon_id");

            builder.Property(x => x.OrderNote)
                .HasMaxLength(500)
                .HasColumnName("order_note");

            builder.Property(x => x.OrderDevice)
                .HasMaxLength(100)
                .HasColumnName("order_device");

            builder.ConfigureReceiver();
            builder.ConfigureBaseEntity();

            builder.HasIndex(x => x.OrderCode)
                .IsUnique();

            builder.HasIndex(x => new { x.OrderUserID, x.CreateAt });
            builder.HasIndex(x => new { x.OrderType, x.CreateAt });

            builder.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.OrderUserID)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Coupon)
                .WithMany()
                .HasForeignKey(x => x.OrderCouponID)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.UserAddress)
                .WithMany()
                .HasForeignKey(x => x.OrderUserAddressID)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
