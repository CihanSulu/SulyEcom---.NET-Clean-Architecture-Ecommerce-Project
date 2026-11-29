using SulyEcom.Application.Interfaces.Repositories.Locations;
using SulyEcom.Domain.Entities.Locations;
using SulyEcom.Persistence.DataAccess.Context;
using SulyEcom.Persistence.DataAccess.Repositories.Base;

namespace SulyEcom.Persistence.DataAccess.Repositories.Locations
{
    public class DistrictRepository : BaseRepository<District>, IDistrictRepository
    {
        public DistrictRepository(AppDbContext _Db) : base(_Db) { }
    }
}
