using SulyEcom.Application.DTO.Features.Users;

namespace SulyEcom.Application.Interfaces.Authorization
{
    public interface IUserAuthorizationService
    {
        UserAuthorizationDto CreateToken(UserDto UserDto);
        UserAuthorizationInfoDto? GetUser();
    }
}
