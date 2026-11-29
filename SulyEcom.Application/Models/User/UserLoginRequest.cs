namespace SulyEcom.Application.Models.User
{
    public class UserLoginRequest
    {
        public string EmailAdress { get; set; } = default!;
        public string Password { get; set; } = default!;
    }
}
