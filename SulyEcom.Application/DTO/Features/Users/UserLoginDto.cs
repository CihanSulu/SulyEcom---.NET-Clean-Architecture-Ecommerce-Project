namespace SulyEcom.Application.DTO.Features.Users
{
    public class UserLoginDto
    {
        public string AccessToken { get; set; } = string.Empty;
        public int AccessTokenExpiredMinute { get; set; }
        public DateTime AccessTokenExpiredDate { get; set; }
        public string RefreshToken { get; set; } = string.Empty;
        public int RefreshTokenExpiredMinute { get; set; }
        public DateTime RefreshTokenExpiredDate { get; set; }
        public UserDto User { get; set; } = default!;
    }
}
