using SulyEcom.Application.Interfaces.Repositories.Locations;
using SulyEcom.Domain.Entities.Locations;
using SulyEcom.Persistence.DataAccess.Context;
using SulyEcom.Persistence.DataAccess.Repositories.Base;

namespace SulyEcom.Persistence.DataAccess.Repositories.Locations
{
    public class CityRepository : BaseRepository<City>, ICityRepository
    {
        public CityRepository(AppDbContext _Db) : base(_Db) { }
    }
}
