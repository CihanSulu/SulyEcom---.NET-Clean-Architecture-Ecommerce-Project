using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SulyEcom.Domain.Entities.Base;
using SulyEcom.Domain.Interfaces;

namespace SulyEcom.Persistence.DataAccess.Configurations.Common
{
    public static class EntityTypeBuilderExtensions
    {
        public static EntityTypeBuilder<TEntity> ConfigureBaseEntity<TEntity>(this EntityTypeBuilder<TEntity> builder) where TEntity : class, IBaseEntity
        {
            builder.Property(x => x.IsDeleted)
                .HasColumnName("is_deleted")
                .HasDefaultValue(false)
                .IsRequired();

            builder.Property(x => x.CreateAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("GETDATE()")
                .IsRequired();

            builder.Property(x => x.UpdateAt)
                .HasColumnName("updated_at")
                .HasDefaultValueSql("GETDATE()")
                .IsRequired();

            builder.HasQueryFilter(x => !x.IsDeleted);
            return builder;
        }

        public static EntityTypeBuilder<TEntity> ConfigureReceiver<TEntity>(this EntityTypeBuilder<TEntity> builder) where TEntity : BaseReceiverEntity
        {
            builder.Property(x => x.ReceiverName)
                .HasColumnName("receiver_name")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.ReceiverSurname)
                .HasColumnName("receiver_surname")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.ReceiverPhone)
                .HasColumnName("receiver_phone")
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsRequired();

            builder.Property(x => x.ReceiverEmailAddress)
                .HasColumnName("receiver_email")
                .HasMaxLength(150);

            builder.Property(x => x.ReceiverCityID)
                .HasColumnName("receiver_city_id");

            builder.Property(x => x.ReceiverDistrictID)
                .HasColumnName("receiver_district_id");

            builder.Property(x => x.ReceiverFullAddress)
                .HasColumnName("receiver_full_address")
                .HasMaxLength(500)
                .IsRequired();

            // İl/ilçe sabit liste: sipariş veya adreste kullanılan bir il/ilçe silinemesin
            builder.HasOne(x => x.ReceiverCity)
                .WithMany()
                .HasForeignKey(x => x.ReceiverCityID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ReceiverDistrict)
                .WithMany()
                .HasForeignKey(x => x.ReceiverDistrictID)
                .OnDelete(DeleteBehavior.Restrict);

            return builder;
        }
    }
}
