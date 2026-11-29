namespace SulyEcom.Application.Models.User
{
    public class UserRegisterRequest
    {
        public string UserFullName { get; set; } = default!;
        public string UserSurname { get; set; } = default!;
        public string UserEmail { get; set; } = default!;
        public string? UserPhoneNumber { get; set; }
        public string UserPassword { get; set; } = default!;
        public string UserPasswordReply { get; set; } = default!;
    }
}
