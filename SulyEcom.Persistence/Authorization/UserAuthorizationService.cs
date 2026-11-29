using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SulyEcom.Application.DTO.Features.Users;
using SulyEcom.Application.Interfaces.Authorization;
using SulyEcom.Persistence.Options;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace SulyEcom.Persistence.Authorization
{
    public class UserAuthorizationService : IUserAuthorizationService
    {
        private readonly JwtOption _JwtOptions;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public UserAuthorizationService(IOptions<JwtOption> JwtOptions, IHttpContextAccessor httpContextAccessor)
        {
            _JwtOptions = JwtOptions.Value;
            _httpContextAccessor = httpContextAccessor;
        }

        public UserAuthorizationDto CreateToken(UserDto UserDto)
        {
            var Token = GetAccessToken(UserDto);
            var RefreshToken = GenerateRefreshToken();

            return new UserAuthorizationDto()
            {
                AccessToken = Token,
                AccessTokenExpiredDate = DateTime.Now.AddMinutes(_JwtOptions.AccessTokenExpirationMinutes),
                AccessTokenExpiredMinute = _JwtOptions.AccessTokenExpirationMinutes,
                RefreshToken = RefreshToken,
                RefreshTokenExpiredDate = DateTime.Now.AddDays(_JwtOptions.RefreshTokenExpirationDays),
                RefreshTokenExpiredMinute = _JwtOptions.RefreshTokenExpirationDays * 24 * 60
            };
        }

        public UserAuthorizationInfoDto? GetUser()
        {
            var UserPrincipal = _httpContextAccessor.HttpContext?.User;
            if (UserPrincipal == null || UserPrincipal.Identity?.IsAuthenticated != true) return null;

            var UserIdString = UserPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            int.TryParse(UserIdString, out int userId);
            return new UserAuthorizationInfoDto
            {
                UserID = userId,
                UserEmail = UserPrincipal.FindFirstValue(ClaimTypes.Email),
                UserFullName = UserPrincipal.FindFirstValue(ClaimTypes.Name),
                UserSurname = UserPrincipal.FindFirstValue(ClaimTypes.Surname),
                UserRole = UserPrincipal.FindFirstValue(ClaimTypes.Role)
            };
        }

        private string GetAccessToken(UserDto User)
        {
            List<Claim> claims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier,User.UserID.ToString()),
                new Claim(ClaimTypes.Email,User.UserEmail.ToString()),
                new Claim(ClaimTypes.Name,User.UserFullName),
                new Claim(ClaimTypes.Surname,User.UserSurname),
                new Claim(ClaimTypes.Role, User.UserRole.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_JwtOptions.Secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _JwtOptions.Issuer,
                audience: _JwtOptions.Audience,
                claims: claims,
                expires: DateTime.Now.AddMinutes(_JwtOptions.AccessTokenExpirationMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        
    }
}
