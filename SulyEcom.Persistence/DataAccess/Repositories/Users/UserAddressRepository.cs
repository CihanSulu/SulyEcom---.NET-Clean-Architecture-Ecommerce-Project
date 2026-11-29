using SulyEcom.Application.Interfaces.Repositories.Users;
using SulyEcom.Domain.Entities.Users;
using SulyEcom.Persistence.DataAccess.Context;
using SulyEcom.Persistence.DataAccess.Repositories.Base;

namespace SulyEcom.Persistence.DataAccess.Repositories.Users
{
    public class UserAddressRepository : BaseRepository<UserAddress>, IUserAddressRepository
    {
        public UserAddressRepository(AppDbContext _Db) : base(_Db) { }
    }
}
