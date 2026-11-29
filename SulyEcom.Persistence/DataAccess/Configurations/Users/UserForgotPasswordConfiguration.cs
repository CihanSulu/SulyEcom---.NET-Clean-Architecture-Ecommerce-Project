using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SulyEcom.Domain.Entities.Users;
using SulyEcom.Persistence.DataAccess.Configurations.Common;

namespace SulyEcom.Persistence.DataAccess.Configurations.Users
{
    internal class UserForgotPasswordConfiguration : IEntityTypeConfiguration<UserForgotPassword>
    {
        public void Configure(EntityTypeBuilder<UserForgotPassword> builder)
        {
            builder.ToTable("tbl_user_forgot_password");

            builder.HasKey(x => x.UserForgotID);
            builder.Property(x => x.UserForgotID).HasColumnName("user_fp_id");
            builder.Property(x => x.UserForgotUserID).HasColumnName("user_fp_user").IsRequired();
            builder.Property(x => x.UserForgotKey).HasColumnName("user_fp_key").HasMaxLength(50).IsRequired();
            builder.Property(x => x.UserForgotKeyUsed).HasColumnName("user_fp_key_used").HasDefaultValue(false).IsRequired();
            builder.Property(x => x.UserForgotExpiredDate).HasColumnName("user_fp_expired_date").IsRequired();
            builder.Property(x => x.CreateAt).HasColumnName("created_at").HasDefaultValueSql("GETDATE()").IsRequired();

            builder.ConfigureBaseEntity();

            builder.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserForgotUserID)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
