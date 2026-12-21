using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Application.Models.User;

namespace SulyEcom.Application.Interfaces.Features.Guest.Users
{
    public interface IUserService
    {
        Task<IBaseResult> Login(UserLoginRequest Request);
        Task<IBaseResult> LoginWithRefreshToken(UserLoginWithRefreshTokenRequest Request);
        Task<IBaseResult> Register(UserRegisterRequest Request);
        Task<IBaseResult> ForgotPasswordCreateKey(UserSendForgotPasswordRequest Request);
        Task<IBaseResult> ForgotPasswordKeyCheck(string Key);
        Task<IBaseResult> ReplacePassword(string Key, UserUpdatePasswordRequest Request);
        Task<IBaseResult> GetProfile();
        Task<IBaseResult> UpdateProfile(UserUpdateRequest Request);
        Task<IBaseResult> ChangePassword(UserChangePasswordRequest Request);
    }
}
