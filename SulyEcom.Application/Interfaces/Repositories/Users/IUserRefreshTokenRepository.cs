using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Domain.Entities.Users;

namespace SulyEcom.Application.Interfaces.Repositories.Users
{
    public interface IUserRefreshTokenRepository : IBaseRepository<UserRefreshToken>
    {
        Task RemoveOldRefreshTokens(int UserID);
    }
}
