using SulyEcom.Domain.Interfaces;

namespace SulyEcom.Domain.Entities.Users
{
    public class UserForgotPassword : IBaseEntity
    {
        public int UserForgotID { get; set; }
        public User User { get; set; } = default!;
        public int UserForgotUserID { get; set; }
        public string UserForgotKey { get; set; } = default!;
        public bool UserForgotKeyUsed { get; set; }
        public DateTime UserForgotExpiredDate { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime UpdateAt { get; set; }
    }
}
