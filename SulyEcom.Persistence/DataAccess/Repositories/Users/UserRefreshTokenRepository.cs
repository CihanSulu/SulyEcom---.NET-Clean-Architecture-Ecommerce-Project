using Microsoft.EntityFrameworkCore;
using SulyEcom.Application.Interfaces.Repositories.Users;
using SulyEcom.Domain.Entities.Users;
using SulyEcom.Persistence.DataAccess.Context;
using SulyEcom.Persistence.DataAccess.Repositories.Base;

namespace SulyEcom.Persistence.DataAccess.Repositories.Users
{
    public class UserRefreshTokenRepository : BaseRepository<UserRefreshToken>, IUserRefreshTokenRepository
    {
        public UserRefreshTokenRepository(AppDbContext _Db) : base(_Db) { }
        public async Task RemoveOldRefreshTokens(int UserID) => await _Db.UserRefreshTokens.Where(x => x.RefreshTokenUserID == UserID).ExecuteUpdateAsync(opt => opt.SetProperty(x => x.IsDeleted, true));
    }
}
