using Microsoft.EntityFrameworkCore;
using SulyEcom.Application.Interfaces.Repositories.Users;
using SulyEcom.Domain.Entities.Users;
using SulyEcom.Persistence.DataAccess.Context;
using SulyEcom.Persistence.DataAccess.Repositories.Base;

namespace SulyEcom.Persistence.DataAccess.Repositories.Users
{
    public class UserCartRepository : BaseRepository<UserCart>, IUserCartRepository
    {
        public UserCartRepository(AppDbContext _Db) : base(_Db) { }

        public async Task<List<UserCart>> GetCart(int UserID) => await _Db.UserCarts
            .Where(_ => _.CartUserID == UserID)
            .Include(_ => _.Product).ThenInclude(_ => _.ProductDiscounts)
            .Include(_ => _.Product).ThenInclude(_ => _.ProductImages)
            .OrderByDescending(_ => _.CreateAt).ThenByDescending(_ => _.CreateAt)
            .AsNoTracking().ToListAsync();

    }
}
