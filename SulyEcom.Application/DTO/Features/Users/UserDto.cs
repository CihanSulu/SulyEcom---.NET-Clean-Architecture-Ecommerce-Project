using SulyEcom.Domain.Enums.Users;

namespace SulyEcom.Application.DTO.Features.Users
{
    public class UserDto
    {
        public int UserID { get; set; }
        public string UserFullName { get; set; } = default!;
        public string UserSurname { get; set; } = default!;
        public string UserEmail { get; set; } = default!;
        public string? UserPhoneNumber { get; set; }
        public string UserRole { get; set; } = default!;
    }
}
