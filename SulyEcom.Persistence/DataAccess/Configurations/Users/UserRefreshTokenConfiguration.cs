using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SulyEcom.Domain.Entities.Users;
using SulyEcom.Persistence.DataAccess.Configurations.Common;

namespace SulyEcom.Persistence.DataAccess.Configurations.Users
{
    public class UserRefreshTokenConfiguration : IEntityTypeConfiguration<UserRefreshToken>
    {
        public void Configure(EntityTypeBuilder<UserRefreshToken> builder)
        {
            builder.ToTable("tbl_user_refresh_tokens");

            builder.HasKey(x => x.RefreshTokenID);

            builder.Property(x => x.RefreshTokenID)
                .HasColumnName("user_refresh_token_id");

            builder.Property(x => x.RefreshTokenUserID)
                .HasColumnName("user_id");

            builder.Property(x => x.RefreshToken)
                .HasColumnName("refresh_token")
                .HasMaxLength(50)
                .IsUnicode(false)
                .IsRequired();

            builder.Property(x => x.RefreshTokenExpiredMinute)
                .HasColumnName("refresh_token_expire_minute");

            builder.Property(x => x.RefreshTokenExpiredDate)
                .HasColumnName("refresh_token_expire_date");


            builder.ConfigureBaseEntity();

            builder.HasIndex(x => x.RefreshToken)
                .IsUnique();

            builder.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.RefreshTokenUserID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
