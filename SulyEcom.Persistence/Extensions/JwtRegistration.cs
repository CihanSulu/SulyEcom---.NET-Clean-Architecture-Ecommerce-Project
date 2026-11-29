using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using SulyEcom.Application.Interfaces.Authorization;
using SulyEcom.Persistence.Authorization;
using SulyEcom.Persistence.Options;
using System.Text;

namespace SulyEcom.Persistence.Extensions
{
    public static class JwtRegistration
    {
        public static IServiceCollection AddJwtServices(this IServiceCollection Services, IConfiguration Configuration)
        {
            Services.Configure<JwtOption>(Configuration.GetSection(JwtOption.SectionName));
            var jwtSettings = Configuration.GetSection("JwtSettings").Get<JwtOption>();

            // Authentication ve JWT Bearer Yapılandırması
            Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings!.Issuer,
                    ValidAudience = jwtSettings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret)),
                    ClockSkew = TimeSpan.Zero // Süre bitiminde toleransı sıfırlar
                };
            });

            Services.AddScoped<IUserAuthorizationService, UserAuthorizationService>();

            return Services;
        }
    }
}
