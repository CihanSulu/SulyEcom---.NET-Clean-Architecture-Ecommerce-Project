using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SulyEcom.Domain.Entities.Users;
using SulyEcom.Domain.Enums.Users;
using SulyEcom.Persistence.DataAccess.Configurations.Common;

namespace SulyEcom.Persistence.DataAccess.Configurations.Users
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("tbl_users");

            builder.HasKey(x => x.UserID);

            builder.Property(x => x.UserID)
                .HasColumnName("user_id");

            builder.Property(x => x.UserFullName)
                .HasColumnName("user_name")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.UserSurname)
                .HasColumnName("user_surname")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.UserEmail)
                .HasColumnName("user_email")
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(x => x.UserPhoneNumber)
                .HasColumnName("user_phone_number")
                .HasMaxLength(20)
                .IsUnicode(false);

            // Düz şifre değil hash tutulacak (BCrypt/Argon2/PBKDF2 çıktıları bu boyuta sığar)
            builder.Property(x => x.UserPassword)
                .HasColumnName("user_password_hash")
                .HasMaxLength(256)
                .IsUnicode(false)
                .IsRequired();

            builder.Property(x => x.UserRole)
                .HasColumnName("user_role")
                .HasDefaultValue(UserRoleEnum.User);

            builder.ConfigureBaseEntity();

            // Silinmiş hesabın e-postası ile tekrar kayıt olunabilsin diye filtreli
            builder.HasIndex(x => x.UserEmail)
                .IsUnique()
                .HasFilter("[is_deleted] = 0");
        }
    }
}
