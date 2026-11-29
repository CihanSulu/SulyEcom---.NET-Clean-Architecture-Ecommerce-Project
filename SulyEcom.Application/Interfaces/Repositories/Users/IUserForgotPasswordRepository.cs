using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Domain.Entities.Users;

namespace SulyEcom.Application.Interfaces.Repositories.Users
{
    public interface IUserForgotPasswordRepository : IBaseRepository<UserForgotPassword>
    {
        Task RemoveOldForgotKeys(int UserID);
    }
}
