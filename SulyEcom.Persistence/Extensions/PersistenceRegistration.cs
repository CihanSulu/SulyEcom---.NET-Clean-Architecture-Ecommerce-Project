using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SulyEcom.Application.Caches;
using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.Features.Guest.Products;
using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Application.Interfaces.Cache;
using SulyEcom.Application.Interfaces.UnitOfWork;
using SulyEcom.Persistence.DataAccess.Context;
using SulyEcom.Persistence.DataAccess.Interceptors;
using SulyEcom.Persistence.DataAccess.Repositories.Products;
using SulyEcom.Persistence.DataAccess.UnitOfWork;
using SulyEcom.Persistence.Files;
using SulyEcom.Persistence.Options;

namespace SulyEcom.Persistence.Extensions
{
    public static class PersistenceRegistration
    {
        public static IServiceCollection AddPersistenceServices(this IServiceCollection Services, IConfiguration Configuration)
        {
            Services.AddDbContext<AppDbContext>(opt =>
            {
                var connectionString = Configuration.GetSection(ConnectionStringOption.SectionName).Get<ConnectionStringOption>();
                opt.UseSqlServer(connectionString!.DefaultConnectionString);
                opt.AddInterceptors(new AuditDbContextInterceptor());
            });

            Services.Scan(scan => scan
            .FromAssemblyOf<ProductRepository>()
            .AddClasses(classes => classes
                .Where(type => type.Name.EndsWith("Repository")))
            .AsImplementedInterfaces()
            .WithScopedLifetime());

            Services.Scan(scan => scan
            .FromAssemblyOf<ProductService>()
            .AddClasses(classes => classes
                .Where(type => type.Name.EndsWith("Service")))
            .AsImplementedInterfaces()
            .WithScopedLifetime());

            Services.Scan(scan => scan
            .FromAssemblyOf<FileService>()
            .AddClasses(classes => classes
                .Where(type => type.Name.EndsWith("Service")))
            .AsImplementedInterfaces()
            .WithScopedLifetime());

            Services.AddMemoryCache();
            Services.AddSingleton<IMemoryCacheService, MemoryCacheService>();

            Services.AddScoped<IUnitOfWork, UnitOfWork>();
            Services.AddScoped<IBaseResult, BaseResult>();
            Services.AddHttpContextAccessor();

            return Services;
        }
    }
}
