using SulyEcom.Application.Interfaces.Repositories.SiteConfigs;
using SulyEcom.Domain.Entities.SiteConfigs;
using SulyEcom.Persistence.DataAccess.Context;
using SulyEcom.Persistence.DataAccess.Repositories.Base;

namespace SulyEcom.Persistence.DataAccess.Repositories.SiteConfigs
{
    public class SiteConfigRepository : BaseRepository<SiteConfig>, ISiteConfigRepository
    {
        public SiteConfigRepository(AppDbContext _Db) : base(_Db) { }
    }
}
