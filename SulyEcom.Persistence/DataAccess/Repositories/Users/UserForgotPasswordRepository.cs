using Microsoft.EntityFrameworkCore;
using SulyEcom.Application.Interfaces.Repositories.Users;
using SulyEcom.Domain.Entities.Users;
using SulyEcom.Persistence.DataAccess.Context;
using SulyEcom.Persistence.DataAccess.Repositories.Base;

namespace SulyEcom.Persistence.DataAccess.Repositories.Users
{
    public class UserForgotPasswordRepository : BaseRepository<UserForgotPassword>, IUserForgotPasswordRepository
    {
        public UserForgotPasswordRepository(AppDbContext _Db) : base(_Db) { }

        public async Task RemoveOldForgotKeys(int UserID) => await _Db.UserForgotPasswords.Where(_ => _.UserForgotUserID == UserID).ExecuteUpdateAsync(opt => opt.SetProperty(x => x.IsDeleted, true));
        
    }
}
