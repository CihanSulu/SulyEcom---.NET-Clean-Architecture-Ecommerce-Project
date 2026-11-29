using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SulyEcom.Application.Mapping;
using System.Reflection;

namespace SulyEcom.Application.Extensions
{
    public static class ApplicationRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection Services, IConfiguration Configuration)
        {
            Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            Services.AddAutoMapper(cfg => { }, typeof(MapperProfile).Assembly);
            return Services;
        }
    }
}
