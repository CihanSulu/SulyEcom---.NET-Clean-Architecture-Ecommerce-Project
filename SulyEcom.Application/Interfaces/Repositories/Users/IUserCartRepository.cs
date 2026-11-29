using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Domain.Entities.Users;

namespace SulyEcom.Application.Interfaces.Repositories.Users
{
    public interface IUserCartRepository : IBaseRepository<UserCart>
    {
        Task<List<UserCart>> GetCart(int UserID);
    }
}
