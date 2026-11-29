namespace SulyEcom.Application.DTO.Features.Users
{
    public class UserAuthorizationInfoDto
    {
        public int UserID { get; set; }
        public string? UserEmail { get; set; }
        public string? UserFullName { get; set; }
        public string? UserSurname { get; set; }
        public string? UserRole { get; set; }
    }
}
