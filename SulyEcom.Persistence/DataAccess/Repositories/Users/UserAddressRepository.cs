using Microsoft.EntityFrameworkCore;
using SulyEcom.Application.Interfaces.Repositories.Users;
using SulyEcom.Domain.Entities.Users;
using SulyEcom.Persistence.DataAccess.Context;
using SulyEcom.Persistence.DataAccess.Repositories.Base;

namespace SulyEcom.Persistence.DataAccess.Repositories.Users
{
    public class UserAddressRepository : BaseRepository<UserAddress>, IUserAddressRepository
    {
        public UserAddressRepository(AppDbContext _Db) : base(_Db) { }

        public async Task<List<UserAddress>> GetAddresses(int UserID) => await _Db.UserAddressies
            .Where(_ => _.UserAddressUserID == UserID)
            .Include(_ => _.ReceiverCity)
            .Include(_ => _.ReceiverDistrict)
            .OrderByDescending(_ => _.CreateAt)
            .AsNoTracking().ToListAsync();

        public async Task<UserAddress?> GetAddress(int UserID, int AddressID) => await _Db.UserAddressies
            .Where(_ => _.UserAddressUserID == UserID && _.UserAddressID == AddressID)
            .Include(_ => _.ReceiverCity)
            .Include(_ => _.ReceiverDistrict)
            .AsNoTracking().FirstOrDefaultAsync();
    }
}
