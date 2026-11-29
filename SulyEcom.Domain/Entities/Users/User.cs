using SulyEcom.Domain.Enums.Users;
using SulyEcom.Domain.Interfaces;

namespace SulyEcom.Domain.Entities.Users
{
    public class User : IBaseEntity
    {
        public int UserID { get; set; }
        public string UserFullName { get; set; } = default!;
        public string UserSurname { get; set; } = default!;
        public string UserEmail { get; set; } = default!;
        public string? UserPhoneNumber { get; set; }
        public string UserPassword { get; set; } = default!;
        public UserRoleEnum UserRole { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime UpdateAt { get; set; }
    }
}
