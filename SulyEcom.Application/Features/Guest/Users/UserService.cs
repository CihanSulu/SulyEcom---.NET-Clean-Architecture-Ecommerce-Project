using AutoMapper;
using Microsoft.AspNetCore.Http;
using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.DTO.Features.Users;
using SulyEcom.Application.Interfaces.Authorization;
using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Application.Interfaces.Features.Guest.Users;
using SulyEcom.Application.Interfaces.Repositories.Users;
using SulyEcom.Application.Interfaces.UnitOfWork;
using SulyEcom.Application.Models.User;
using SulyEcom.Domain.Entities.Users;
using SulyEcom.Domain.Enums.Users;
using System.Net;
using System.Security.Cryptography;

namespace SulyEcom.Application.Features.Guest.Users
{
    public class UserService(IUserRepository _UserRepository, 
        IUserRefreshTokenRepository _UserRefreshTokenRepository, 
        IUnitOfWork _UnitOfWork, 
        IMapper _Mapper, 
        IUserAuthorizationService _UserAuthorizationService,
        IUserForgotPasswordRepository _UserForgotPasswordRepository
        ) : IUserService
    {
        public async Task<IBaseResult> Login(UserLoginRequest Request)
        {
            var User = _UserRepository.Where(_ => _.UserEmail == Request.EmailAdress);
            if (User == null || !BCrypt.Net.BCrypt.Verify(Request.Password, User.UserPassword)) return BaseResult.Fail("Kullanıcı adı veya şifre hatalı.", HttpStatusCode.Unauthorized);

            var UserDto = _Mapper.Map<UserDto>(User);
            await _UserRefreshTokenRepository.RemoveOldRefreshTokens(User.UserID);
            var token = _UserAuthorizationService.CreateToken(UserDto);
           
            var NewToken = new UserRefreshToken()
            {
                User = User,
                RefreshToken = token.RefreshToken,
                RefreshTokenExpiredDate = token.RefreshTokenExpiredDate,
                RefreshTokenExpiredMinute = token.RefreshTokenExpiredMinute,
            };
            await _UserRefreshTokenRepository.AddAsync(NewToken);
            await _UnitOfWork.CommitAsync();

            var response = _Mapper.Map<UserLoginDto>(token);
            response.User = UserDto;
            return BaseResult<UserLoginDto>.Success(response);
        }

        public async Task<IBaseResult> LoginWithRefreshToken(UserLoginWithRefreshTokenRequest Request)
        {
            var RefreshToken = _UserRefreshTokenRepository.Where(_ => _.RefreshToken == Request.RefreshToken);
            if (RefreshToken is null) return BaseResult.Fail("Tanımsız token", HttpStatusCode.NotFound);
            if(RefreshToken?.RefreshTokenExpiredDate == null || RefreshToken.RefreshTokenExpiredDate < DateTime.Now) return BaseResult.Fail("", HttpStatusCode.Unauthorized);

            var User = await _UserRepository.GetByIdAsync(RefreshToken.RefreshTokenUserID);
            if (User is null) return BaseResult.Fail("Tanımsız kullanıcı", HttpStatusCode.NotFound);

            var UserDto = _Mapper.Map<UserDto>(User);
            RefreshToken.IsDeleted = true;
            var token = _UserAuthorizationService.CreateToken(UserDto);

            var NewToken = new UserRefreshToken()
            {
                User = User,
                RefreshToken = token.RefreshToken,
                RefreshTokenExpiredDate = token.RefreshTokenExpiredDate,
                RefreshTokenExpiredMinute = token.RefreshTokenExpiredMinute,
            };
            await _UserRefreshTokenRepository.AddAsync(NewToken);
            await _UnitOfWork.CommitAsync();

            var response = _Mapper.Map<UserLoginDto>(token);
            response.User = UserDto;
            return BaseResult<UserLoginDto>.Success(response);
        }

        public async Task<IBaseResult> Register(UserRegisterRequest Request)
        {
            var AlreadyUserControl = await _UserRepository.AnyAsync(_ => _.UserEmail == Request.UserEmail);
            if (AlreadyUserControl) return BaseResult.Fail("Bu e-posta adresi zaten kullanılıyor. E-posta adresi size ait ise şifremi sıfırla adımlarından yeni şifre talep edebilirsiniz.", HttpStatusCode.BadRequest);
            
            var User = _Mapper.Map<User>(Request);
            User.UserPassword = BCrypt.Net.BCrypt.HashPassword(User.UserPassword);
            await _UserRepository.AddAsync(User);
            await _UnitOfWork.CommitAsync();
            return BaseResult.Success();
        }

        public async Task<IBaseResult> ForgotPasswordCreateKey(UserSendForgotPasswordRequest Request)
        {
            var User = _UserRepository.Where(_ => _.UserEmail == Request.UserEmail);
            if(User is not null)
            {
                await _UserForgotPasswordRepository.RemoveOldForgotKeys(User.UserID);
                byte[] RandomBytes = RandomNumberGenerator.GetBytes(32);
                string Key = Convert.ToBase64String(RandomBytes).Replace("+", "-").Replace("/", "_").TrimEnd('=');

                var NewUserForgotPassword = new UserForgotPassword()
                {
                    UserForgotUserID = User.UserID,
                    UserForgotExpiredDate = DateTime.Now.AddMinutes(10),
                    UserForgotKey = Key
                };
                await _UserForgotPasswordRepository.AddAsync(NewUserForgotPassword);
                await _UnitOfWork.CommitAsync();
            }
            return BaseResult.Success("Bu e-posta adresine kayıtlı bir hesap mevcut ise şifre sıfırlama bağlantısı gönderildi.");
        }

        public async Task<IBaseResult> ForgotPasswordKeyCheck(string Key)
        {
            var ForgotKey = await _UserForgotPasswordRepository.AnyAsync(_ => _.UserForgotKey == Key && _.UserForgotExpiredDate > DateTime.Now);
            if (!ForgotKey) return BaseResult.Fail("", HttpStatusCode.NotFound);

            return BaseResult.Success();
        }

        public async Task<IBaseResult> ReplacePassword(string Key, UserUpdatePasswordRequest Request)
        {
            var ForgotKey = _UserForgotPasswordRepository.Where(_ => _.UserForgotKey == Key && _.UserForgotExpiredDate > DateTime.Now);
            if (ForgotKey is null) return BaseResult.Fail("", HttpStatusCode.NotFound);

            var User = _UserRepository.Where(_ => _.UserID == ForgotKey.UserForgotUserID);
            if (User is null) return BaseResult.Fail("Kullanıcı bulunamadı.", HttpStatusCode.NotFound);

            User.UserPassword = BCrypt.Net.BCrypt.HashPassword(Request.UserPassword);
            ForgotKey.IsDeleted = true;
            await _UnitOfWork.CommitAsync();
            return BaseResult.Success("Şifre başarıyla güncellendi");
        }

        public async Task<IBaseResult> GetProfile()
        {
            var UserInfo = _UserAuthorizationService.GetUser();

            var User = await _UserRepository.GetByIdAsync(UserInfo!.UserID);
            if (User is null) return BaseResult.Fail("Kullanıcı bulunamadı.", HttpStatusCode.NotFound);

            return BaseResult<UserDto>.Success(_Mapper.Map<UserDto>(User));
        }

        public async Task<IBaseResult> UpdateProfile(UserUpdateRequest Request)
        {
            var UserInfo = _UserAuthorizationService.GetUser();

            var User = await _UserRepository.GetByIdAsync(UserInfo!.UserID);
            if (User is null) return BaseResult.Fail("Kullanıcı bulunamadı.", HttpStatusCode.NotFound);

            _Mapper.Map(Request, User);
            await _UnitOfWork.CommitAsync();
            return BaseResult.Success("Bilgileriniz başarıyla güncellendi");
        }

        public async Task<IBaseResult> ChangePassword(UserChangePasswordRequest Request)
        {
            var UserInfo = _UserAuthorizationService.GetUser();

            var User = await _UserRepository.GetByIdAsync(UserInfo!.UserID);
            if (User is null) return BaseResult.Fail("Kullanıcı bulunamadı.", HttpStatusCode.NotFound);
            if (!BCrypt.Net.BCrypt.Verify(Request.UserCurrentPassword, User.UserPassword)) return BaseResult.Fail("Mevcut şifre hatalı.", HttpStatusCode.BadRequest);

            User.UserPassword = BCrypt.Net.BCrypt.HashPassword(Request.UserPassword);
            await _UnitOfWork.CommitAsync();
            await _UserRefreshTokenRepository.RemoveOldRefreshTokens(User.UserID);
            return BaseResult.Success("Şifre başarıyla güncellendi");
        }
    }
}
