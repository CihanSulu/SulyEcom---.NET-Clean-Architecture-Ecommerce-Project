using SulyEcom.Domain.Interfaces;

namespace SulyEcom.Domain.Entities.Users
{
    public class UserRefreshToken : IBaseEntity
    {
        public int RefreshTokenID { get; set; }
        public User User { get; set; } = default!;
        public int RefreshTokenUserID { get; set; }
        public string RefreshToken { get; set; } = default!;
        public int RefreshTokenExpiredMinute { get; set; }
        public DateTime RefreshTokenExpiredDate { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime UpdateAt { get; set; }
    }
}
